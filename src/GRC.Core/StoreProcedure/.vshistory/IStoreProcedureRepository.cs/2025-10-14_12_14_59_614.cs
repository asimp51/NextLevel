using Abp.Domain.Repositories;
using Dapper;
using GRC.InternalAudit;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace GRC.StoreProcedure
{
    public interface IStoreProcedureRepository : IRepository<InternalAuditSchedule>
    {

        Task<List<dynamic>> GetStoreProcedureService(string query, SqlParameter[] Parameters);
        Task<dynamic> GetStoreProcedureService2(string query, SqlParameter[] Parameters);

        Task SetStoreProcedureService(string query);
        dynamic GetStoreProcedureService3(string query, SqlParameter[] Parameters);

        List<dynamic> GetStoreProcedureService1(string query, SqlParameter[] Parameters);

        /// <summary>
        /// Get two separate result sets from a stored procedure
        /// Returns a tuple: (FirstResultSet, SecondResultSet)
        /// </summary>
        Task<(List<dynamic> firstResultSet, List<dynamic> secondResultSet)> GetTwoResultSets(string query, SqlParameter[] Parameters);

        /// <summary>
        /// Get three separate result sets from a stored procedure
        /// Returns a tuple: (FirstResultSet, SecondResultSet, ThirdResultSet)
        /// </summary>
        Task<(List<dynamic> firstResultSet, List<dynamic> secondResultSet, List<dynamic> thirdResultSet)> GetThreeResultSets(string query, SqlParameter[] Parameters);

        Task<(List<dynamic> firstResultSet, List<dynamic> secondResultSet, List<dynamic> thirdResultSet, List<dynamic> forthResultSet)> GetFourResultSets(string query, SqlParameter[] Parameters);

        // Task<List<dynamic>> GetConsultancyService(string query);


        //#region Dapper
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>
        //Task<IEnumerable<TblConsultant>> DGetAllAsync(int id);


        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>

        //Task DDeleteRowAsync(int id);

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>


        //Task<TblConsultant> DGetAsync(int id);

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>


        //Task<int> DSaveRangeAsync(IEnumerable<TblConsultant> list);



        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>

        //Task<TblConsultant> DInsertAsync(TblConsultant t);

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>

        //Task<TblConsultant> DUpdateAsync(TblConsultant t);


        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="query"></param>
        ///// <returns></returns>

        //Task<IEnumerable<TblConsultant>> DExcuteSpType(string query, DynamicParameters Parameters);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>


        Task<IEnumerable<dynamic>> DExcuteSpAnonmious(string query, DynamicParameters Parameters);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>


        Task<dynamic> DExecuteScalar(string query, DynamicParameters Parameters);


        //#endregion

    }
}
