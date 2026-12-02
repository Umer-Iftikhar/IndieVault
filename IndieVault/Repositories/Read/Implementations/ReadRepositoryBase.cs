using System.Data;
using Dapper;
using IndieVault.DTOs;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace IndieVault.Repositories.Read.Implementations
{
    // Base class for every Dapper-backed read repository. Every read goes through a stored
    // procedure. By convention, the procedure's first result set is always a single
    // StoredProcedureResponseDto row (ResponseCode/ResponseMessage); the CATCH branch of every
    // procedure returns the same number of result sets as the TRY branch, just empty, so the data
    // result sets are always safe to read regardless of whether the call succeeded.
    public abstract class ReadRepositoryBase
    {
        private readonly IConfiguration _configuration;
        protected readonly ILogger _logger;

        protected ReadRepositoryBase(IConfiguration configuration, ILogger logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        protected MySqlConnection CreateConnection()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            return new MySqlConnection(connectionString);
        }

        // Runs a stored procedure, reads the status result set, then lets the caller read whichever
        // further result sets that procedure returns (in order) through the GridReader.
        protected async Task<StoredProcedureResponseDto> ExecuteAsync(string procedureName, object parameters,
            CancellationToken cancellationToken, Func<SqlMapper.GridReader, Task> readData)
        {
            using var connection = CreateConnection();
            var command = new CommandDefinition(procedureName, ToProcedureParameters(parameters),
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            using var multi = await connection.QueryMultipleAsync(command);

            var status = await multi.ReadFirstAsync<StoredProcedureResponseDto>();
            await readData(multi);

            if (status.IsSuccess)
            {
                _logger.LogInformation("{Procedure} returned {Code}: {Message}", procedureName, status.ResponseCode, status.ResponseMessage);
            }
            else
            {
                _logger.LogError("{Procedure} returned {Code}: {Message}", procedureName, status.ResponseCode, status.ResponseMessage);
            }

            return status;
        }

        // Convenience overload for the common case: one data result set, mapped to a single type.
        protected async Task<List<T>> QueryListAsync<T>(string procedureName, object parameters, CancellationToken cancellationToken)
        {
            List<T> rows = new();
            var status = await ExecuteAsync(procedureName, parameters, cancellationToken, async multi =>
            {
                rows = (await multi.ReadAsync<T>()).ToList();
            });
            ThrowIfFailed(procedureName, status);
            return rows;
        }

        // The procedures name their parameters p_Xxx, while callers pass new { Xxx = ... }.
        // MySqlConnector matches stored procedure parameters by name, so add the prefix here.
        private static DynamicParameters ToProcedureParameters(object parameters)
        {
            var result = new DynamicParameters();
            foreach (var property in parameters.GetType().GetProperties())
            {
                result.Add("p_" + property.Name, property.GetValue(parameters));
            }
            return result;
        }

        protected static void ThrowIfFailed(string procedureName, StoredProcedureResponseDto status)
        {
            if (!status.IsSuccess)
            {
                throw new InvalidOperationException($"{procedureName} failed ({status.ResponseCode}): {status.ResponseMessage}");
            }
        }
    }
}
