using System.Text.Json.Serialization;

namespace Backend2;

public sealed class Product
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("price")]
    public double Price { get; init; }

    [JsonPropertyName("description")]
    public string Description { get; init; } = "";

    [JsonPropertyName("image")]
    public string Image { get; init; } = "";
}

public sealed class Category
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("description")]
    public string Description { get; init; } = "";
}

public sealed class User
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; init; } = "";

    [JsonPropertyName("last_name")]
    public string LastName { get; init; } = "";

    [JsonPropertyName("email")]
    public string Email { get; init; } = "";
}

public sealed class ProductsResponse
{
    [JsonPropertyName("results")]
    public IReadOnlyList<Product> Results { get; init; } = [];
}

public sealed class OrderResponse
{
    [JsonPropertyName("id")]
    public long Id { get; init; }
}
