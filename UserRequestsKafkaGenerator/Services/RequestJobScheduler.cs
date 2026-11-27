using System.Collections.Concurrent;
using UserRequestsKafkaGenerator.Exceptions;
using UserRequestsKafkaGenerator.Models;

namespace UserRequestsKafkaGenerator.Services;

public class RequestJobScheduler : IDisposable
{
    private readonly KafkaProducerService _producer;
    private readonly ConcurrentDictionary<string, RequestJob> _jobs = new();

    public RequestJobScheduler(KafkaProducerService producer)
    {
        _producer = producer;
    }

    public void Add(int userId, string endpoint, int rpm)
    {
        Validate(endpoint, rpm);

        var job = new RequestJob(userId, endpoint, rpm);
        if (!_jobs.TryAdd(Key(userId, endpoint), job))
        {
            job.Cts.Dispose();
            throw new JobAlreadyExistsException();
        }

        StartLoop(job);
    }

    public void Update(int userId, string currentEndpoint, string newEndpoint, int newRpm)
    {
        Validate(newEndpoint, newRpm);

        if (!_jobs.TryRemove(Key(userId, currentEndpoint), out var job))
        {
            throw new JobNotFoundException();
        }

        var newKey = Key(userId, newEndpoint);
        if (newKey != Key(userId, currentEndpoint) && _jobs.ContainsKey(newKey))
        {
            _jobs[Key(userId, currentEndpoint)] = job;
            throw new JobAlreadyExistsException();
        }

        lock (job)
        {
            job.Endpoint = newEndpoint;
            job.Rpm = newRpm;
        }

        _jobs[newKey] = job;
    }

    public void Dispose()
    {
        foreach (var job in _jobs.Values)
        {
            job.Cts.Cancel();
            job.Cts.Dispose();
        }

        _jobs.Clear();
    }

    private void StartLoop(RequestJob job)
    {
        _ = Task.Factory.StartNew(
            () => RunAsync(job),
            job.Cts.Token,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default).Unwrap();
    }

    private async Task RunAsync(RequestJob job)
    {
        try
        {
            while (!job.Cts.IsCancellationRequested)
            {
                string endpoint;
                int rpm;
                lock (job)
                {
                    endpoint = job.Endpoint;
                    rpm = job.Rpm;
                }

                await _producer.SendAsync(new KafkaEvent(job.UserId, endpoint), job.Cts.Token);

                lock (job)
                {
                    rpm = job.Rpm;
                }

                await Task.Delay(TimeSpan.FromSeconds(60.0 / rpm), job.Cts.Token);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private static void Validate(string endpoint, int rpm)
    {
        if (string.IsNullOrWhiteSpace(endpoint) || rpm <= 0)
        {
            throw new IncorrectJobException();
        }
    }

    private static string Key(int userId, string endpoint) => $"{userId}:{endpoint}";
}
