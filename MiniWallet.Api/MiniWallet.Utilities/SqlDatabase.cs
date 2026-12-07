using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace MiniWallet.Utilities.SqlServer;

public sealed class SqlDatabase
{
    private readonly string _connectionString;

    public SqlDatabase(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<T> QuerySingleAsync<T>(string procedure, object? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(procedure, parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<T>(command);
    }

    public async Task<T?> QuerySingleOrDefaultAsync<T>(string procedure, object? parameters = null, CancellationToken cancellationToken = default)
    where T : class     
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(procedure, parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<T>(command);
    }

    public async Task<int> ExecuteAsync(string procedure, object? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(procedure, parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command);
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(string procedure, object? parameters = null, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(procedure, parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

        var rows = await connection.QueryAsync<T>(command);
        return rows.AsList();
    }
}