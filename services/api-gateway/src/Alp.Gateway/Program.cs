using Yarp.ReverseProxy;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapReverseProxy();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "gateway" }));

app.Run();