using System.Text.Encodings.Web;
using System.Text.Json;
using Backend2;

var builder = WebApplication.CreateBuilder(args);

if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")))
{
    builder.WebHost.UseUrls("http://0.0.0.0:8081");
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

app.UseCors();

var jsonOptions = new JsonSerializerOptions
{
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
};

var orderId = 0L;

app.MapGet("/products", () =>
    Products.All.Count == 0
        ? Results.NoContent()
        : Results.Json(new ProductsResponse { Results = Products.All }, jsonOptions));

app.MapGet("/categories", () =>
{
    Category[] categories =
    [
        new() { Id = 1, Name = "Сырые", Description = "Для особых ценителей" },
        new() { Id = 2, Name = "Аль денте", Description = "В лучших традициях итальянской кухни" },
        new() { Id = 3, Name = "Сваренные", Description = "Неувядающая классика" },
    ];

    return Results.Json(categories, jsonOptions);
});

app.MapPost("/orders", async () =>
{
    var id = Interlocked.Increment(ref orderId);

    if (ordersStore is not null)
    {
        await ordersStore.SaveOrderAsync(id);
    }

    return Results.Json(new OrderResponse { Id = id }, jsonOptions);
});

app.MapGet("/auth/whoami", () =>
    Results.Json(new User
    {
        Id = 1,
        FirstName = "Иван",
        LastName = "Иванов",
        Email = "momolover@mail.ru",
    }, jsonOptions));

app.MapGet("/health", () => Results.Ok());

app.Run();
