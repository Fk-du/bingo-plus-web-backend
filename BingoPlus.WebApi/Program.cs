using Scalar.AspNetCore;
using BingoPlus.Application;
using BingoPlus.Application.Extensions;
using BingoPlus.Infrastructure;
using BingoPlus.WebApi.Exceptions;
using BingoPlus.WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHealthChecksConfiguration();

builder.Services.AddExceptionHandler<CustomExceptionHandler>()
            .AddProblemDetails();

var app = builder.Build();

app.MapApiEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHealthChecks();

app.MapScalarApiReference(options =>
{
    options.WithTheme(ScalarTheme.DeepSpace);
    options.WithDefaultHttpClient(
        ScalarTarget.CSharp,
        ScalarClient.HttpClient);
});

app.UseHttpsRedirection();
app.UseExceptionHandler();

app.Run();
