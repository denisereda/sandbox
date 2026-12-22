using System.Text.Encodings.Web;
using System.Text.Json;
using Backend2;
using Serilog;
using Serilog.Events;

const string logOutputTemplate =
    "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}";

var builder = WebApplication.CreateBuilder(args);

var loggingEnabled = GetBool("LOG_ENABLED", false);
var logDirectory = GetEnv("LOG_DIR", "/var/log/sandbox/backend2");

if (loggingEnabled)
{
    var loggerConfiguration = new LoggerConfiguration()
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .WriteTo.Console(outputTemplate: logOutputTemplate);

    if (TryCreateLogDirectory(logDirectory))
    {
        loggerConfiguration.WriteTo.File(
            Path.Combine(logDirectory, "backend-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14,
            shared: true,
            outputTemplate: logOutputTemplate);
    }
    else
    {
        Console.Error.WriteLine(
            $"Cannot write logs to '{logDirectory}'. Continuing with stdout logging only.");
    }

    Log.Logger = loggerConfiguration.CreateLogger();
    builder.Host.UseSerilog();
}
else
{
    builder.Logging.ClearProviders();
}

var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}
else if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")))
{
    builder.WebHost.UseUrls("http://0.0.0.0:81");
}

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

OrdersStore? ordersStore = null;
if (OrdersStore.IsEnabled)
{
    ordersStore = await OrdersStore.CreateAsync();
}

var app = builder.Build();

if (loggingEnabled)
{
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set(
                "ClientIP",
                httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown");
            diagnosticContext.Set(
                "UserAgent",
                httpContext.Request.Headers.UserAgent.ToString());
        };
    });
}

app.UseCors();

var jsonOptions = new JsonSerializerOptions
{
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

var orderId = 0L;

app.MapGet("/products", (ILogger<Program> logger) =>
{
    logger.LogInformation("Action: list products, count={Count}", Products.All.Count);

    return Products.All.Count == 0
        ? Results.NoContent()
        : Results.Json(new ProductsResponse { Results = Products.All }, jsonOptions);
});

app.MapGet("/categories", (ILogger<Program> logger) =>
{
    Category[] categories =
    [
        new() { Id = 1, Name = "Сырые", Description = "Для особых ценителей" },
        new() { Id = 2, Name = "Аль денте", Description = "В лучших традициях итальянской кухни" },
        new() { Id = 3, Name = "Сваренные", Description = "Неувядающая классика" },
    ];

    logger.LogInformation("Action: list categories, count={Count}", categories.Length);

    return Results.Json(categories, jsonOptions);
});

app.MapPost("/orders", async (ILogger<Program> logger) =>
{
    var id = Interlocked.Increment(ref orderId);

    if (ordersStore is not null)
    {
        await ordersStore.SaveOrderAsync(id);
    }

    logger.LogInformation("Action: create order, order_id={OrderId}", id);

    return Results.Json(new OrderResponse { Id = id }, jsonOptions);
});

app.MapGet("/auth/whoami", (ILogger<Program> logger) =>
{
    var user = new User
    {
        Id = 1,
        FirstName = "Иван",
        LastName = "Иванов",
        Email = "momolover@mail.ru",
    };

    logger.LogInformation("Action: get current user, user_id={UserId}", user.Id);

    return Results.Json(user, jsonOptions);
});

app.MapGet("/health", () => Results.Ok());

app.Run();

static string GetEnv(string key, string defaultValue)
{
    var value = Environment.GetEnvironmentVariable(key);
    return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
}

static bool GetBool(string key, bool defaultValue)
{
    return bool.TryParse(Environment.GetEnvironmentVariable(key), out var value)
        ? value
        : defaultValue;
}

static bool TryCreateLogDirectory(string directory)
{
    try
    {
        Directory.CreateDirectory(directory);
        return true;
    }
    catch
    {
        return false;
    }
}
