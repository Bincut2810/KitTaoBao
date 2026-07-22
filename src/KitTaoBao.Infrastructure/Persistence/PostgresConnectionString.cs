using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace KitTaoBao.Infrastructure.Persistence;

/// <summary>
/// Neon / managed Postgres connection-string defaults for Production and Staging.
/// Does not override keys already present in the connection string.
/// </summary>
public static class PostgresConnectionString
{
    public static string EnsureProductionCompatibility(string connectionString, IConfiguration configuration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        var envName = configuration[HostDefaults.EnvironmentKey]
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environments.Production;

        if (!string.Equals(envName, Environments.Production, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(envName, "Staging", StringComparison.OrdinalIgnoreCase))
        {
            return connectionString;
        }

        // Prefer: use SSL when the server offers it (Neon), fall back for local Docker Postgres.
        // Explicit SSL Mode in the connection string always wins (e.g. Neon: Require, compose: Disable).
        if (!ContainsKey(connectionString, "SSL Mode") && !ContainsKey(connectionString, "Ssl Mode"))
        {
            var hostIsNeon = connectionString.Contains("neon.tech", StringComparison.OrdinalIgnoreCase);
            connectionString += hostIsNeon ? ";SSL Mode=Require" : ";SSL Mode=Prefer";
        }

        if (!ContainsKey(connectionString, "Trust Server Certificate"))
        {
            connectionString += ";Trust Server Certificate=true";
        }

        if (!ContainsKey(connectionString, "Timeout"))
        {
            connectionString += ";Timeout=30";
        }

        if (!ContainsKey(connectionString, "Pooling"))
        {
            connectionString += ";Pooling=true";
        }

        if (!ContainsKey(connectionString, "Maximum Pool Size") && !ContainsKey(connectionString, "MaxPoolSize"))
        {
            connectionString += ";Maximum Pool Size=20";
        }

        return connectionString;
    }

    private static bool ContainsKey(string connectionString, string key) =>
        connectionString.Contains(key + "=", StringComparison.OrdinalIgnoreCase)
        || connectionString.Contains(key + " =", StringComparison.OrdinalIgnoreCase);
}
