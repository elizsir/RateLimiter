using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using RateLimiter.Reader.Application.Abstractions;
using RateLimiter.Reader.Application.Exceptions;
using RateLimiter.Reader.Domain.Models;

namespace RateLimiter.Reader.Infrastructure.Kafka;

public sealed class UserRequestConsumer : IHostedService
{
    private readonly IUserRequestService _userRequestService;
    private readonly KafkaSettings _settings;
    private readonly ILogger<UserRequestConsumer> _logger;
    private CancellationTokenSource? _cts;
    private Task? _consumeTask;

    public UserRequestConsumer(
        IUserRequestService userRequestService,
        IOptions<KafkaSettings> options,
        ILogger<UserRequestConsumer> logger)
    {
        _userRequestService = userRequestService;
        _settings = options.Value;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _consumeTask = Task.Factory.StartNew(
            () => ConsumeAsync(_cts.Token),
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default).Unwrap();

        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_cts is not null)
        {
            await _cts.CancelAsync();
        }

        if (_consumeTask is null)
        {
            return;
        }

        await _consumeTask.WaitAsync(cancellationToken);
    }

    private async Task ConsumeAsync(CancellationToken cancellationToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            GroupId = _settings.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(_settings.Topic);

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                ConsumeResult<string, string>? result;
                try
                {
                    result = consumer.Consume(cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (ConsumeException ex)
                {
                    _logger.LogWarning(ex, "Kafka consume failed");
                    continue;
                }

                if (result?.Message?.Value is null)
                {
                    continue;
                }

                UserRequest? request;
                try
                {
                    request = JsonSerializer.Deserialize<UserRequest>(result.Message.Value);
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Kafka message is not a user request");
                    continue;
                }

                if (request is null || string.IsNullOrWhiteSpace(request.Endpoint))
                {
                    continue;
                }

                try
                {
                    await _userRequestService.HandleAsync(request, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (RateLimitExceededException)
                {
                    _logger.LogWarning("RPM limit exceeded, user blocked");
                }
                catch (UserBlockedException)
                {
                    _logger.LogInformation("Blocked request skipped");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to handle user request");
                }
            }
        }
        finally
        {
            consumer.Close();
        }
    }
}
