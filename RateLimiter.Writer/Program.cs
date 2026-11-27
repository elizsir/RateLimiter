using RateLimiter.Writer.Infrastructure.Extensions;
using RateLimiter.Writer.Presentation.Extensions;
using RateLimiter.Writer.Presentation.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddPresentation();

var app = builder.Build();

app.MapGrpcService<WriterRpcService>();
app.MapGrpcReflectionService();

await app.RunAsync("http://*:5001");