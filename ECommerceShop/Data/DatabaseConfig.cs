using Npgsql;

namespace ECommerceShop.Data;

/// <summary>
/// Lit la chaîne de connexion PostgreSQL depuis la configuration.
/// Ordre : ConnectionStrings:DefaultConnection (env ConnectionStrings__DefaultConnection), puis DATABASE_URL.
/// Les URI postgresql://user:pass@host/db?sslmode=require (format Neon) sont converties au format Npgsql.
/// </summary>
public static class DatabaseConfig
{
    public static string? GetConnectionString(IConfiguration config)
    {
        var value = config.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(value))
            value = config["DATABASE_URL"];
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();
        return value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            || value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
            ? FromUri(value)
            : value;
    }

    private static string FromUri(string url)
    {
        var uri = new Uri(url);
        var userInfo = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            SslMode = SslMode.Require,
        };

        // Paramètres de l'URI (?sslmode=require&channel_binding=require ...)
        foreach (var part in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = part.Split('=', 2);
            var key = Uri.UnescapeDataString(kv[0]).ToLowerInvariant();
            var val = kv.Length > 1 ? Uri.UnescapeDataString(kv[1]) : "";
            switch (key)
            {
                case "sslmode":
                    if (Enum.TryParse<SslMode>(val.Replace("-", ""), true, out var mode)) builder.SslMode = mode;
                    break;
                case "channel_binding":
                    if (Enum.TryParse<ChannelBinding>(val, true, out var cb)) builder.ChannelBinding = cb;
                    break;
            }
        }
        return builder.ConnectionString;
    }
}
