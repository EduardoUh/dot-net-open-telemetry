using Npgsql;
using OpenTelemetryDotNet.Application.Contracts.Persistence;
using System.Data;

namespace OpenTelemetryDotNet.Infrastructure.Persistence;
public class DbConnectionFactory
(
    string connectionString
) : IDbConnectionFactory
{
    private readonly string _connectionString = connectionString;

    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(_connectionString);

        await connection.OpenAsync(cancellationToken);

        return connection;
    }
}
