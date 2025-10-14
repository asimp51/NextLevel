using Abp.Data;
using Abp.EntityFrameworkCore;
using Dapper;
using GRC.EntityFrameworkCore.Repositories;
using GRC.InternalAudit;
using GRC.StoreProcedure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Dynamic;
using static Abp.Domain.Uow.AbpDataFilters;

namespace GRC.EntityFrameworkCore.StoreProcedure
{
  
    public class StoreProcedureRepository : GRCRepositoryBase<InternalAuditSchedule>, IStoreProcedureRepository
    {
        private readonly IActiveTransactionProvider _transactionProvider;
        // public IDbConnection connect;
        public StoreProcedureRepository(IDbContextProvider<GRCDbContext> dbContextProvider, IActiveTransactionProvider transactionProvider)
            : base(dbContextProvider)
        {
            _transactionProvider = transactionProvider;

        }
        //  public IDbConnection connect =>  new SqlConnection(Context.Database.GetDbConnection().ConnectionString);

        //   public IDbConnection connect => Context.Database.GetDbConnection();

        private DbCommand CreateCommand(string commandText, CommandType commandType, SqlParameter[] parameters)
        {
            var command = Context.Database.GetDbConnection().CreateCommand();

            command.CommandText = commandText;
            command.CommandType = commandType;
            command.CommandTimeout = 300;
            command.Transaction = GetActiveTransaction();
            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    command.Parameters.Add(parameter);
                }
            }
            return command;
        }

        private async Task EnsureConnectionOpenAsync()
        {
            var connection = Context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
            }
        }

        private void EnsureConnectionOpen()
        {
            var connection = Context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
            {
                 connection.Open();
            }
        }
        private async Task EnsureConnectionCloseAsync()
        {
            var connection = Context.Database.GetDbConnection();

            if (connection.State == ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }

        private void EnsureConnectionClose()
        {
            var connection = Context.Database.GetDbConnection();

            if (connection.State == ConnectionState.Open)
            {
                 connection.Close();
            }
        }

        private DbTransaction GetActiveTransaction()
        {
            return (DbTransaction)_transactionProvider.GetActiveTransaction(new ActiveTransactionProviderArgs
    {
        {"ContextType", typeof(GRCDbContext) },
        {"MultiTenancySide", MultiTenancySide }
    });
        }

        public async Task<List<dynamic>> GetStoreProcedureService(string query, SqlParameter[] Parameters)
        {
            await EnsureConnectionOpenAsync();
            try
            {
                using (var command = CreateCommand(query, CommandType.StoredProcedure, Parameters))
                {
                    using (var dataReader = await command.ExecuteReaderAsync())
                    {
                        var result = new List<dynamic>();

                        while (dataReader.Read())
                        {
                            result.Add(SqlDataReaderToExpando(dataReader));
                        }
                        dataReader.NextResult();

                        while (dataReader.Read())
                        {
                            result.Add(SqlDataReaderToExpando(dataReader));
                        }

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<dynamic> GetStoreProcedureService2(string query, SqlParameter[] Parameters)
        {
            await EnsureConnectionOpenAsync();
            try
            {
                using (var command = CreateCommand(query, CommandType.StoredProcedure, Parameters))
                {
                    using (var dataReader = await command.ExecuteReaderAsync())
                    {
                        var result = new List<dynamic>();

                        while (dataReader.Read())
                        {
                            result.Add(SqlDataReaderToExpando(dataReader));
                        }
                        dataReader.NextResult();

                        while (dataReader.Read())
                        {
                            result.Add(SqlDataReaderToExpando(dataReader));
                        }

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        public async Task SetStoreProcedureService(string query)
        {
            await EnsureConnectionOpenAsync();
            try
            {
                using (var command = CreateCommand(query, CommandType.Text, null))
                {
                    await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Get two separate result sets from a stored procedure
        /// Returns a tuple with both result sets separated
        /// </summary>
        public async Task<(List<dynamic> firstResultSet, List<dynamic> secondResultSet)> GetTwoResultSets(string query, SqlParameter[] Parameters)
        {
            await EnsureConnectionOpenAsync();
            try
            {
                using (var command = CreateCommand(query, CommandType.StoredProcedure, Parameters))
                {
                    using (var dataReader = await command.ExecuteReaderAsync())
                    {
                        var firstResultSet = new List<dynamic>();
                        var secondResultSet = new List<dynamic>();

                        // Read first result set
                        while (dataReader.Read())
                        {
                            firstResultSet.Add(SqlDataReaderToExpando(dataReader));
                        }

                        // Move to second result set
                        if (await dataReader.NextResultAsync())
                        {
                            // Read second result set
                            while (dataReader.Read())
                            {
                                secondResultSet.Add(SqlDataReaderToExpando(dataReader));
                            }
                        }

                        return (firstResultSet, secondResultSet);
                    }
                }
            }
            catch (Exception ex)
            {
                return (new List<dynamic>(), new List<dynamic>());
            }
        }

        /// <summary>
        /// Get three separate result sets from a stored procedure
        /// Returns a tuple with all three result sets separated
        /// </summary>
        public async Task<(List<dynamic> firstResultSet, List<dynamic> secondResultSet, List<dynamic> thirdResultSet)> GetThreeResultSets(string query, SqlParameter[] Parameters)
        {
            await EnsureConnectionOpenAsync();
            try
            {
                using (var command = CreateCommand(query, CommandType.StoredProcedure, Parameters))
                {
                    using (var dataReader = await command.ExecuteReaderAsync())
                    {
                        var firstResultSet = new List<dynamic>();
                        var secondResultSet = new List<dynamic>();
                        var thirdResultSet = new List<dynamic>();

                        // Read first result set
                        while (dataReader.Read())
                        {
                            firstResultSet.Add(SqlDataReaderToExpando(dataReader));
                        }

                        // Move to second result set
                        if (await dataReader.NextResultAsync())
                        {
                            // Read second result set
                            while (dataReader.Read())
                            {
                                secondResultSet.Add(SqlDataReaderToExpando(dataReader));
                            }
                        }

                        // Move to third result set
                        if (await dataReader.NextResultAsync())
                        {
                            // Read third result set
                            while (dataReader.Read())
                            {
                                thirdResultSet.Add(SqlDataReaderToExpando(dataReader));
                            }
                        }

                        return (firstResultSet, secondResultSet, thirdResultSet);
                    }
                }
            }
            catch (Exception ex)
            {
                return (new List<dynamic>(), new List<dynamic>(), new List<dynamic>());
            }
        }


        public async Task<(List<dynamic> firstResultSet, List<dynamic> secondResultSet, List<dynamic> thirdResultSet, List<dynamic> forthResultSet)> GetFourResultSets(string query, SqlParameter[] Parameters)
        {
            await EnsureConnectionOpenAsync();
            try
            {
                using (var command = CreateCommand(query, CommandType.StoredProcedure, Parameters))
                {
                    using (var dataReader = await command.ExecuteReaderAsync())
                    {
                        var firstResultSet = new List<dynamic>();
                        var secondResultSet = new List<dynamic>();
                        var thirdResultSet = new List<dynamic>();
                        var forthResultSet = new List<dynamic>();
                        // Read first result set
                        while (dataReader.Read())
                        {
                            firstResultSet.Add(SqlDataReaderToExpando(dataReader));
                        }

                        // Move to second result set
                        if (await dataReader.NextResultAsync())
                        {
                            // Read second result set
                            while (dataReader.Read())
                            {
                                secondResultSet.Add(SqlDataReaderToExpando(dataReader));
                            }
                        }

                        // Move to third result set
                        if (await dataReader.NextResultAsync())
                        {
                            // Read third result set
                            while (dataReader.Read())
                            {
                                thirdResultSet.Add(SqlDataReaderToExpando(dataReader));
                            }
                        }
                        // Move to forth result set
                        if (await dataReader.NextResultAsync())
                        {
                            // Read forth result set
                            while (dataReader.Read())
                            {
                                forthResultSet.Add(SqlDataReaderToExpando(dataReader));
                            }
                        }

                        return (firstResultSet, secondResultSet, thirdResultSet,forthResultSet);
                    }
                }
            }
            catch (Exception ex)
            {
                return (new List<dynamic>(), new List<dynamic>(), new List<dynamic>(), new List<dynamic>());
            }
        }

        private dynamic SqlDataReaderToExpando(DbDataReader reader)
        {
            var expandoObject = new ExpandoObject() as IDictionary<string, object>;

            for (var i = 0; i < reader.FieldCount; i++)
                expandoObject.Add(reader.GetName(i), reader[i] == DBNull.Value ? null : reader[i]);

            return expandoObject;
        }


        public List<dynamic> GetStoreProcedureService1(string query, SqlParameter[] Parameters)
        {
            EnsureConnectionOpen();
            try
            {
                using (var command = CreateCommand(query, CommandType.StoredProcedure, Parameters))
                {
                    using (var dataReader =  command.ExecuteReader())
                    {
                        var result = new List<dynamic>();

                        while (dataReader.Read())
                        {
                            result.Add(SqlDataReaderToExpando(dataReader));
                        }
                        dataReader.NextResult();

                        while (dataReader.Read())
                        {
                            result.Add(SqlDataReaderToExpando(dataReader));
                        }

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public dynamic GetStoreProcedureService3(string query, SqlParameter[] Parameters)
        {
            EnsureConnectionOpen();
            try
            {
                using (var command = CreateCommand(query, CommandType.StoredProcedure, Parameters))
                {
                    using (var dataReader = command.ExecuteReader())
                    {
                        var result = new List<dynamic>();

                        while (dataReader.Read())
                        {
                            result.Add(SqlDataReaderToExpando(dataReader));
                        }
                        dataReader.NextResult();

                        while (dataReader.Read())
                        {
                            result.Add(SqlDataReaderToExpando(dataReader));
                        }

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        public async Task<IEnumerable<dynamic>> DExcuteSpAnonmious(string query, DynamicParameters Parameters)
        {
            try
            {
                using (var connection = Context.Database.GetDbConnection())
                {
                    return await connection.QueryAsync<dynamic>(query, Parameters, commandType: CommandType.StoredProcedure, transaction: GetActiveTransaction());
                }
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public async Task<dynamic> DExecuteScalar(string query, DynamicParameters Parameters)
        {
            using (var connection = Context.Database.GetDbConnection())
            {
                return await connection.QueryAsync<dynamic>(query, Parameters, commandType: CommandType.StoredProcedure, transaction: GetActiveTransaction());
            }

        }
        //  private IEnumerable<PropertyInfo> GetProperties => typeof(TblConsultant).GetProperties();

        //#region Dapper
        //public async Task<IEnumerable<TblConsultant>> DGetAllAsync(int id)
        //{
        //    using (var connection = connect)
        //    {
        //        //  string query = String.Format("Select * from dbo.\"{0}\"WHERE TenantId=@Id", new { Id = id }, typeof(TblConsultant).Name);
        //        return await connection.QueryAsync<TblConsultant>($"SELECT * FROM {typeof(TblConsultant).Name} WHERE TenantId=@Id", new { Id = id });
        //    }
        //}

        //public async Task DDeleteRowAsync(int id)
        //{
        //    using (var connection = connect)
        //    {
        //        string query = String.Format("DELETE * from dbo.\"{0}\"WHERE Id=@Id", new { Id = id }, typeof(TblConsultant).Name);

        //        await connection.ExecuteAsync(query);
        //    }
        //}

        //public async Task<TblConsultant> DGetAsync(int id)
        //{
        //    using (var connection = Connection)
        //    {

        //        var result = await connection.QuerySingleOrDefaultAsync<TblConsultant>($"SELECT * FROM {typeof(TblConsultant).Name} WHERE Id=@Id", new { Id = id });
        //        if (result == null)
        //            throw new KeyNotFoundException(String.Format("\"{0}\" with id [\"{1}\"] could not be found.", typeof(TblConsultant).Name, id));

        //        return result;
        //    }
        //}

        //public async Task<TblConsultant> DGetAsync(string title)
        //{
        //    using (var connection = Connection)
        //    {

        //        var result = await connection.QuerySingleOrDefaultAsync<TblConsultant>($"SELECT * FROM {typeof(TblConsultant).Name} WHERE Id=@Id", new { Id = title });
        //        if (result == null)
        //            throw new KeyNotFoundException(String.Format("\"{0}\" with id [\"{1}\"] could not be found.", typeof(TblConsultant).Name, title));

        //        return result;
        //    }
        //}

        //public async Task<int> DSaveRangeAsync(IEnumerable<TblConsultant> list)
        //{
        //    var inserted = 0;
        //    var query = GenerateInsertQuery();
        //    using (var connection = Connection)
        //    {
        //        inserted += await connection.ExecuteAsync(query, list);
        //    }

        //    return inserted;
        //}




        //public async Task<TblConsultant> DInsertAsync(TblConsultant t)
        //{
        //    var insertQuery = GenerateInsertQuery();
        //    insertQuery += $"SELECT * FROM {typeof(TblConsultant).Name} WHERE Id=SCOPE_IDENTITY()";
        //    using (var connection = Connection)
        //    {
        //        //   try
        //        //   {
        //        var result = await connection.QueryFirstAsync<TblConsultant>(insertQuery, t);
        //        //    }
        //        //   catch(Exception ex)
        //        //   {
        //        //     throw ex;
        //        //   }
        //        return result;
        //    }

        //}

        //private string GenerateInsertQuery()
        //{
        //    var insertQuery = new StringBuilder($"INSERT INTO {typeof(TblConsultant).Name} ");

        //    insertQuery.Append("(");

        //    var properties = GenerateListOfProperties(GetProperties);
        //    properties.ForEach(prop => {
        //        if (!prop.Equals("Id"))
        //        {
        //            insertQuery.Append($"[{prop}],");
        //        }
        //    });

        //    insertQuery
        //        .Remove(insertQuery.Length - 1, 1)
        //        .Append(") VALUES (");

        //    properties.ForEach(prop => {
        //        if (!prop.Equals("Id"))
        //        {
        //            insertQuery.Append($"@{prop},");
        //        }
        //    });

        //    insertQuery
        //        .Remove(insertQuery.Length - 1, 1)
        //        .Append(")");

        //    return insertQuery.ToString();
        //}

        //public async Task<TblConsultant> DUpdateAsync(TblConsultant t)
        //{
        //    var updateQuery = GenerateUpdateQuery();

        //    using (var connection = Connection)
        //    {
        //        try
        //        {
        //            await connection.QueryAsync(updateQuery, t);
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //    }
        //    return t;
        //}

        //private string GenerateUpdateQuery()
        //{
        //    var updateQuery = new StringBuilder($"UPDATE {typeof(TblConsultant).Name} SET ");
        //    var properties = GenerateListOfProperties(GetProperties);

        //    properties.ForEach(property =>
        //    {
        //        if (!property.Equals("Id"))
        //        {
        //            updateQuery.Append($"{property}=@{property},");
        //        }
        //    });

        //    updateQuery.Remove(updateQuery.Length - 1, 1); //remove last comma
        //    updateQuery.Append(" WHERE Id=@Id");

        //    return updateQuery.ToString();
        //}

        //private static List<string> GenerateListOfProperties(IEnumerable<PropertyInfo> listOfProperties)
        //{
        //    var properties = (from prop in listOfProperties
        //                      let attributes = prop.GetCustomAttributes(typeof(DescriptionAttribute), false)
        //                      where ((attributes.Length <= 0 || (attributes[0] as DescriptionAttribute)?.Description != "ignore") && !prop.PropertyType.FullName.Contains("GRCDbContext"))
        //                      select prop.Name).ToList();
        //    return properties;
        //}


        //public async Task<IEnumerable<TblConsultant>> DExcuteSpType(string query, DynamicParameters Parameters)
        //{
        //    using (var connection = Connection)
        //    {
        //        return await connection.QueryAsync<TblConsultant>(query, Parameters, commandType: CommandType.StoredProcedure);
        //    }

        //}





        //#endregion

    }

}
