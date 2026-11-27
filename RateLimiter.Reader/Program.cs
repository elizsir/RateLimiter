using RateLimiter.Reader.Application.Extensions;
using RateLimiter.Reader.Controllers;
using RateLimiter.Reader.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddUserRequestConsumer();
builder.Services.AddGrpc();
builder.Services.AddGrpcReflection();

var app = builder.Build();

app.MapGrpcService<ReaderController>(); 
app.MapGrpcReflectionService();

await app.RunAsync("http://*:5000");