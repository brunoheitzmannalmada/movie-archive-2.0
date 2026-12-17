using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using MovieArchive.Api.Observability;
using MovieArchive.Application.Interfaces;
using MovieArchive.Application.Services;
using MovieArchive.Infrastructure.Repositories;
using MovieArchive.Application.Exceptions;
using MovieArchive.Api.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Structured, machine-readable logs, written to stdout.
builder.Logging.ClearProviders();
builder.Logging.Configure(options =>
    options.ActivityTrackingOptions = ActivityTrackingOptions.TraceId | ActivityTrackingOptions.SpanId);
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
    options.UseUtcTimestamp = true;
});

builder.Services.AddHealthChecks();
builder.Services.AddMovieArchiveTelemetry(builder.Configuration, builder.Environment);

builder.Services.AddSingleton<IMovieRepository, InMemoryMovieRepository>();

builder.Services.AddScoped<MovieService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("MoviesWrite", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Admin");
    });
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features
            .Get<IExceptionHandlerFeature>()?.Error;

        var result = exception switch
        {
            DuplicateMovieException => Results.Problem(
                statusCode: 409,
                title: "Movie already exists",
                detail: exception.Message),

            BadHttpRequestException badRequest => Results.Problem(
                statusCode: badRequest.StatusCode,
                title: "Invalid HTTP request"),

            ArgumentException => Results.Problem(
                statusCode: 400,
                title: "Invalid movie data",
                detail: exception.Message),

            _ => Results.Problem(
                statusCode: 500,
                title: "Internal server error")
        };

        await result.ExecuteAsync(context);
    });
});

app.UseAuthentication();
app.UseAuthorization();

// Infrastructure-only endpoint: no movie entities or business rules yet.
app.MapGet("/api/v1/system/ping", (ILogger<Program> logger) =>
{
    using var activity = TelemetrySource.Activities.StartActivity("system.ping");
    TelemetrySource.PingRequests.Add(1);

    logger.LogInformation("System ping handled: {Operation}", "system.ping");

    return Results.Ok(new
    {
        status = "ok",
        service = "movie-archive-api",
        traceId = Activity.Current?.TraceId.ToString()
    });
});

// Liveness only. Readiness dependencies (database, etc.) will come later.
app.MapHealthChecks("/health/live");

app.MapGet("/api/v1/movies", (int? decade, MovieService movieService) =>
{
    return Results.Ok(movieService.GetMovies(decade));
});

app.MapGet("/api/v1/movies/{id:int}", (int id, MovieService movieService) =>
{
    var movie = movieService.GetMovieById(id);

    return movie is not null
        ? Results.Ok(movie)
        : Results.NotFound();
});

app.MapPost("/api/v1/movies",
    (CreateMovieRequest request, MovieService movieService) =>
{
    var movie = movieService.CreateMovie(
        request.Id,
        request.Title,
        request.Year
    );

    return Results.Created($"/api/v1/movies/{movie.Id}", movie);
}).RequireAuthorization("MoviesWrite");

app.Run();

// Supports future in-process API integration tests.
public partial class Program { }
