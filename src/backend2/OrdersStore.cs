using Npgsql;

namespace Backend2;

public sealed class OrdersStore
{
    private readonly string _connectionString;

    private OrdersStore(string connectionString)
    {
        _connectionString = connectionString;
    }

    public static bool IsEnabled =>
        bool.TryParse(Environment.GetEnvironmentVariable("DB_ENABLED"), out var enabled) && enabled;

    public static async Task<OrdersStore> CreateAsync()
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = GetEnv("DB_HOST", "localhost"),
            Port = int.TryParse(GetEnv("DB_PORT", "5432"), out var port) ? port : 5432,
            Username = GetEnv("DB_USER", "postgres"),
            Password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "",
            Database = GetEnv("DB_NAME", "postgres"),
            SslMode = Enum.TryParse<SslMode>(GetEnv("DB_SSLMODE", "disable"), ignoreCase: true, out var sslMode)
                ? sslMode
                : SslMode.Disable,
        };

        var store = new OrdersStore(builder.ConnectionString);

        await using var connection = new NpgsqlConnection(store._connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            """
            CREATE TABLE IF NOT EXISTS orders (
                id BIGSERIAL PRIMARY KEY,
                order_id BIGINT NOT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT now()
            )
            """,
            connection);
        await command.ExecuteNonQueryAsync();

        return store;
    }

    public async Task SaveOrderAsync(long orderId)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("INSERT INTO orders (order_id) VALUES ($1)", connection);
        command.Parameters.AddWithValue(orderId);
        await command.ExecuteNonQueryAsync();
    }

    private static string GetEnv(string key, string defaultValue)
    {
        var value = Environment.GetEnvironmentVariable(key);
        return string.IsNullOrEmpty(value) ? defaultValue : value;
    }
}
