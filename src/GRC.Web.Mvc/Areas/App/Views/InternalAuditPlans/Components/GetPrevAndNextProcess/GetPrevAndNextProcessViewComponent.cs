using Abp.Domain.Repositories;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using PowerfulExtensions.Linq;
using GRC.QMS.InternalAudit.Question;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;

namespace GRC.Web.Areas.App.Views.InternalAuditPlans.Components.GetPrevAndNextProcess
{
    public class GetPrevAndNextProcessViewComponent : GRCViewComponent
    {
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public GetPrevAndNextProcessViewComponent(IStoreProcedureRepository storeProcedureRepository)
        {
            _storeProcedureRepository = storeProcedureRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(int? Id, int? ChecklistSubClauseId,int? OrganizationProcessId)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@Id", Id),
                new  SqlParameter("@SubId", ChecklistSubClauseId),
                new  SqlParameter("@OrgId", OrganizationProcessId),
                new  SqlParameter("@TenantId", AbpSession.TenantId)

            };
            var SPdata = ObjectMapper.Map<dynamic>(await _storeProcedureRepository.GetStoreProcedureService("GetPrevAndNextQuestionProcess", parameters));
            ViewBag.Button = SPdata;


            return View();


        }
        //    public class LambdaEqualityComparer<TSource, TDest> :
        //IEqualityComparer<TSource>
        //    {
        //        private Func<TSource, TDest> _selector;

        //        public LambdaEqualityComparer(Func<TSource, TDest> selector)
        //        {
        //            _selector = selector;
        //        }

        //        public bool Equals(TSource obj, TSource other)
        //        {
        //            return _selector(obj).Equals(_selector(other));
        //        }

        //        public int GetHashCode(TSource obj)
        //        {
        //            return _selector(obj).GetHashCode();
        //        }
        //    }

        //    public static IEnumerable<TSource> Distinct<TSource, TCompare>(
        //this IEnumerable<TSource> source, Func<TSource, TCompare> selector)
        //    {
        //        return source.Distinct(new LambdaEqualityComparer<TSource, TCompare>(selector));
        //    }
        //public static IEnumerable<TSource> DistinctBy<TSource, TKey>
        //  (this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        //{
        //    HashSet<TKey> seenKeys = new HashSet<TKey>();
        //    foreach (TSource element in source)
        //    {
        //        if (seenKeys.Add(keySelector(element)))
        //        {
        //            yield return element;
        //        }
        //    }
        //}
    }


}
