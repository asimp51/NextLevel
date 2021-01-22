using Abp.Domain.Entities;
using Abp.EntityFrameworkCore;
using Abp.EntityFrameworkCore.Repositories;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace GRC.EntityFrameworkCore.Repositories
{
    /// <summary>
    /// Base class for custom repositories of the application.
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    /// <typeparam name="TPrimaryKey">Primary key type of the entity</typeparam>
    public abstract class GRCRepositoryBase<TEntity, TPrimaryKey> : EfCoreRepositoryBase<GRCDbContext, TEntity, TPrimaryKey>
        where TEntity : class, IEntity<TPrimaryKey>
    {
        protected GRCRepositoryBase(IDbContextProvider<GRCDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        //add your common methods for all repositories
        private IEnumerable<PropertyInfo> GetProperties => typeof(TEntity).GetProperties();

        #region Dapper
        public async Task<IEnumerable<TEntity>> DGetAllAsync(int id)
        {
            using (var connection = Connection)
            {
                //  string query = String.Format("Select * from dbo.\"{0}\"WHERE CompanyId=@Id", new { Id = id }, typeof(TEntity).Name);
                return await connection.QueryAsync<TEntity>($"SELECT * FROM {typeof(TEntity).Name} WHERE CompanyId=@Id", new { Id = id });
            }
        }

        public async Task DDeleteRowAsync(int id)
        {
            using (var connection = Connection)
            {
                string query = String.Format("DELETE * from dbo.\"{0}\"WHERE Id_Num=@Id", new { Id = id }, typeof(TEntity).Name);

                await connection.ExecuteAsync(query);
            }
        }

        public async Task<TEntity> DGetAsync(int id)
        {
            using (var connection = Connection)
            {

                var result = await connection.QuerySingleOrDefaultAsync<TEntity>($"SELECT * FROM {typeof(TEntity).Name} WHERE Id_Num=@Id", new { Id = id });
                if (result == null)
                    throw new KeyNotFoundException(String.Format("\"{0}\" with id [\"{1}\"] could not be found.", typeof(TEntity).Name, id));

                return result;
            }
        }

        public async Task<TEntity> DGetAsync(string title)
        {
            using (var connection = Connection)
            {

                var result = await connection.QuerySingleOrDefaultAsync<TEntity>($"SELECT * FROM {typeof(TEntity).Name} WHERE Id_Num=@Id", new { Id = title });
                if (result == null)
                    throw new KeyNotFoundException(String.Format("\"{0}\" with id [\"{1}\"] could not be found.", typeof(TEntity).Name, title));

                return result;
            }
        }

        public async Task<int> DSaveRangeAsync(IEnumerable<TEntity> list)
        {
            var inserted = 0;
            var query = GenerateInsertQuery();
            using (var connection = Connection)
            {
                inserted += await connection.ExecuteAsync(query, list);
            }

            return inserted;
        }




        public async Task<TEntity> DInsertAsync(TEntity t)
        {
            var insertQuery = GenerateInsertQuery();
            insertQuery += $"SELECT * FROM {typeof(TEntity).Name} WHERE Id_Num=SCOPE_IDENTITY()";
            using (var connection = Connection)
            {
                //   try
                //   {
                var result = await connection.QueryFirstAsync<TEntity>(insertQuery, t);
                //    }
                //   catch(Exception ex)
                //   {
                //     throw ex;
                //   }
                return result;
            }

        }

        private string GenerateInsertQuery()
        {
            var insertQuery = new StringBuilder($"INSERT INTO {typeof(TEntity).Name} ");

            insertQuery.Append("(");

            var properties = GenerateListOfProperties(GetProperties);
            properties.ForEach(prop => {
                if (!prop.Equals("Id_Num"))
                {
                    insertQuery.Append($"[{prop}],");
                }
            });

            insertQuery
                .Remove(insertQuery.Length - 1, 1)
                .Append(") VALUES (");

            properties.ForEach(prop => {
                if (!prop.Equals("Id_Num"))
                {
                    insertQuery.Append($"@{prop},");
                }
            });

            insertQuery
                .Remove(insertQuery.Length - 1, 1)
                .Append(")");

            return insertQuery.ToString();
        }

        public async Task<TEntity> DUpdateAsync(TEntity t)
        {
            var updateQuery = GenerateUpdateQuery();

            using (var connection = Connection)
            {
                try
                {
                    await connection.QueryAsync(updateQuery, t);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return t;
        }

        private string GenerateUpdateQuery()
        {
            var updateQuery = new StringBuilder($"UPDATE {typeof(TEntity).Name} SET ");
            var properties = GenerateListOfProperties(GetProperties);

            properties.ForEach(property =>
            {
                if (!property.Equals("Id_Num"))
                {
                    updateQuery.Append($"{property}=@{property},");
                }
            });

            updateQuery.Remove(updateQuery.Length - 1, 1); //remove last comma
            updateQuery.Append(" WHERE Id_Num=@Id_Num");

            return updateQuery.ToString();
        }

        private static List<string> GenerateListOfProperties(IEnumerable<PropertyInfo> listOfProperties)
        {
            var properties = (from prop in listOfProperties
                              let attributes = prop.GetCustomAttributes(typeof(DescriptionAttribute), false)
                              where ((attributes.Length <= 0 || (attributes[0] as DescriptionAttribute)?.Description != "ignore") && !prop.PropertyType.FullName.Contains("GRCDbContext"))
                              select prop.Name).ToList();
            return properties;
        }


        public async Task<IEnumerable<TEntity>> DExcuteSpType(string query, DynamicParameters Parameters)
        {
            using (var connection = Connection)
            {
                return await connection.QueryAsync<TEntity>(query, Parameters, commandType: CommandType.StoredProcedure);
            }

        }
        public async Task<IEnumerable<TEntity>> DExcuteSpType<TEntity>(string query, DynamicParameters Parameters)
        {
            using (var connection = Connection)
            {
                return await connection.QueryAsync<TEntity>(query, Parameters);
            }
        }


        public async Task<IEnumerable<dynamic>> DExcuteSpAnonmious(string query, DynamicParameters Parameters)
        {
            using (var connection = Connection)
            {
                return await connection.QueryAsync<dynamic>(query, Parameters, commandType: CommandType.StoredProcedure);
            }


        }
        public async Task<dynamic> DExecuteScalar(string query, DynamicParameters Parameters)
        {
            using (var connection = Connection)
            {
                return await connection.QueryAsync<dynamic>(query, Parameters, commandType: CommandType.StoredProcedure);
            }

        }

   
        #endregion
    }

    /// <summary>
    /// Base class for custom repositories of the application.
    /// This is a shortcut of <see cref="GRCRepositoryBase{TEntity,TPrimaryKey}"/> for <see cref="int"/> primary key.
    /// </summary>
    /// <typeparam name="TEntity">Entity type</typeparam>
    public abstract class GRCRepositoryBase<TEntity> : GRCRepositoryBase<TEntity, int>
        where TEntity : class, IEntity<int>
    {
        protected GRCRepositoryBase(IDbContextProvider<GRCDbContext> dbContextProvider)
            : base(dbContextProvider)
        {

        }

        //do not add any method here, add to the class above (since this inherits it)!!!
    }
}
