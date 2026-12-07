using System.ClientModel.Primitives;
using System.Reflection;
using System.Text.Json;
using Azure.Identity;
using FluentValidation;
using Gamedex.Api.Data;
using Gamedex.Api.Features;
using Gamedex.Api.Infrastructure;
using Gamedex.Api.Services;
using HealthChecks.CosmosDb;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.AI;
using OpenAI;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

builder.Services.AddProblemDetails();

builder.Services.AddOptions<ApiKeyAuthenticationOptions>(ApiKeyAuthenticationDefaults.AuthenticationScheme)
    .BindConfiguration(ApiKeyAuthenticationOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddAuthentication(ApiKeyAuthenticationDefaults.AuthenticationScheme)
    .AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(ApiKeyAuthenticationDefaults.AuthenticationScheme, null);

builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter(SearchGamesEndpoint.RateLimitPolicy, limiter =>
    {
        limiter.PermitLimit = 30;
        limiter.Window = TimeSpan.FromMinutes(1);
    });
});

builder.Services.AddSingleton(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("Cosmos");

    return builder.Environment.IsDevelopment()
        ? new CosmosClient(connectionString, new CosmosClientOptions { ConnectionMode = ConnectionMode.Gateway, UseSystemTextJsonSerializerWithOptions = new(JsonSerializerDefaults.Web) })
        : new CosmosClient(connectionString, new DefaultAzureCredential(), new CosmosClientOptions { ConnectionMode = ConnectionMode.Direct, UseSystemTextJsonSerializerWithOptions = new(JsonSerializerDefaults.Web) });
});

builder.Services.AddSingleton<CosmosContainers>();

builder.Services.AddHealthChecks()
    .AddAzureCosmosDB(
        optionsFactory: _ => new AzureCosmosDbHealthCheckOptions
        {
            DatabaseId = CosmosContainers.DatabaseName,
            ContainerIds = [CosmosContainers.GamesContainerName]
        },
        tags: ["ready"]);

#pragma warning disable OPENAI001
builder.Services.AddSingleton(_ =>
{
    var options = new OpenAIClientOptions { Endpoint = new Uri(builder.Configuration.GetConnectionString("OpenAI")!) };
    var tokenPolicy = new BearerTokenPolicy(new DefaultAzureCredential(), "https://ai.azure.com/.default");

    return new OpenAIClient(tokenPolicy, options)
        .GetEmbeddingClient("text-embedding-3-small")
        .AsIEmbeddingGenerator();
});
#pragma warning restore OPENAI001

builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<ApiInfoDocumentTransformer>();
    options.AddDocumentTransformer<ApiKeySecurityDocumentTransformer>();
    options.AddOperationTransformer<ApiKeySecurityOperationTransformer>();
});

builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors =
    [
        typeof(ValidationBehavior<,>)
    ];
});

builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

var app = builder.Build();

app.UseSerilogRequestLogging(options =>
    options.GetLevel = (context, _, exception) => context switch
    {
        _ when exception is not null || context.Response.StatusCode >= 500 => LogEventLevel.Error,
        _ when context.Request.Path.StartsWithSegments("/health") => LogEventLevel.Verbose,
        _ => LogEventLevel.Information
    });
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapCreateGameEndpoint();
app.MapGetGameEndpoint();
app.MapUpdateGameEndpoint();
app.MapDeleteGameEndpoint();
app.MapSearchGamesEndpoint();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

await app.RunAsync();
