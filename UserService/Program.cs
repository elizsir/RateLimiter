using UserService.Infrastructure.Extensions;
using UserService.Presentation.Extensions;
using UserService.Presentation.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddPresentation();

var app = builder.Build();

app.MapGrpcService<UserRpcService>();

await app.RunAsync("http://*:5002");