using Dapper;
using System.Data;
using static Dapper.SqlMapper;

public interface ISqlHelper
{
    IEnumerable<T> QuerySP<T>(string spName, DynamicParameters parameters, IDbTransaction transaction = null);
    T QuerySingleOrDefault<T>(string spName, DynamicParameters parameters, IDbTransaction transaction = null);
    GridReader QueryMultipleSP(string storedProcedureName, DynamicParameters parameters);
    int ExecuteSP(string spName, DynamicParameters parameters, IDbTransaction transaction = null);
}

public class SqlHelper : ISqlHelper
{
    private readonly IDbConnection _db;

    public SqlHelper(IDbConnection db)
    {
        _db = db;
    }

    public IEnumerable<T> QuerySP<T>(string spName, DynamicParameters parameters, IDbTransaction transaction = null)
    {
        return _db.Query<T>(spName, parameters, commandType: CommandType.StoredProcedure, transaction: transaction);
    }

    public T QuerySingleOrDefault<T>(string spName, DynamicParameters parameters, IDbTransaction transaction = null)
    {
        return _db.QuerySingleOrDefault<T>(
            spName,
            param: parameters,
            transaction: transaction,
            commandTimeout: null,
            commandType: CommandType.StoredProcedure);
    }

    public GridReader QueryMultipleSP(string storedProcedureName, DynamicParameters parameters)
    {
        return _db.QueryMultiple(storedProcedureName, parameters, commandType: CommandType.StoredProcedure);
    }

    public int ExecuteSP(string spName, DynamicParameters parameters, IDbTransaction transaction = null)
    {
        return _db.Execute(spName, parameters, commandType: CommandType.StoredProcedure, transaction: transaction);
    }
}
