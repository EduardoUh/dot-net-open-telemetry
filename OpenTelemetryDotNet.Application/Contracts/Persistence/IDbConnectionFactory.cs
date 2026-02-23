using System.Data;

namespace OpenTelemetryDotNet.Application.Contracts.Persistence;
public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
