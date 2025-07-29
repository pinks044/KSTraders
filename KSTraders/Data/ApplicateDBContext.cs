using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using static Dapper.SqlMapper;

public interface ISqlHelper
{
    IEnumerable<T> QuerySP<T>(string spName, DynamicParameters parameters, IDbTransaction transaction = null);
    T QuerySingleOrDefault<T>(string spName, DynamicParameters parameters, IDbTransaction transaction = null, CommandType commandType = CommandType.StoredProcedure);
    GridReader QueryMultipleSP(string storedProcedureName, DynamicParameters parameters, CommandType commandType = CommandType.StoredProcedure);
    int ExecuteSP(string spName, DynamicParameters parameters, IDbTransaction transaction = null);
    int ExecuteNonQuery(string procedureName, DynamicParameters parameters, CommandType commandType);
    T ExecuteScalar<T>(string spName, DynamicParameters parameters);
    GridReader ExecuteProcedureWithMultipleResults(string procedureName, object parameters);

}

public class SqlHelper : ISqlHelper
{
    //Private field to hold the database connection
    private readonly IDbConnection _db; 

    //Constructor to initialize the database connection
    public SqlHelper(IDbConnection db)
    {
        _db = db;  
    }

    //Methods to execute stored procedures using Dapper
    //QuerySP<T> – Get Multiple Records
    public IEnumerable<T> QuerySP<T>(string spName, DynamicParameters parameters, IDbTransaction transaction = null)
    {
        return _db.Query<T>(spName, parameters, commandType: CommandType.StoredProcedure, transaction: transaction);
    }

    //QuerySingleOrDefault<T> – Get Single Record
    public T QuerySingleOrDefault<T>(string spName, DynamicParameters parameters, IDbTransaction transaction = null, CommandType commandType = CommandType.StoredProcedure)
    {
        return _db.QuerySingleOrDefault<T>(
            spName,
            param: parameters,
            transaction: transaction,
            commandTimeout: null,
            commandType: CommandType.StoredProcedure);
    }

    //QueryMultipleSP – Get Multiple Records from Multiple Result Sets
    public GridReader QueryMultipleSP(string storedProcedureName, DynamicParameters parameters, CommandType commandType = CommandType.StoredProcedure)
    {
        return _db.QueryMultiple(storedProcedureName, parameters, commandType: CommandType.StoredProcedure);
    }

    //ExecuteSP – Execute a Stored Procedure that does not return any records
    public int ExecuteSP(string spName, DynamicParameters parameters, IDbTransaction transaction = null)
    {
        return _db.Execute(spName, parameters, commandType: CommandType.StoredProcedure, transaction: transaction);
    }

    //ExecuteNonQuery – Execute a Stored Procedure with a specific command type
    public int ExecuteNonQuery(string procedureName, DynamicParameters parameters, CommandType commandType)
    {      
      return _db.Execute(procedureName, parameters, commandType: commandType);
    }
    public T ExecuteScalar<T>(string spName, DynamicParameters parameters)
    {
        return _db.ExecuteScalar<T>(spName, parameters, commandType: CommandType.StoredProcedure);
    }
    public GridReader ExecuteProcedureWithMultipleResults(string procedureName, object parameters)
    {
        return _db.QueryMultiple(procedureName, parameters, commandType: CommandType.StoredProcedure);
    }

}
