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

namespace GRC.Web.Areas.App.Views.Objectives.Components.ChecklistProgress
{
    public class ChecklistProgressViewComponent : GRCViewComponent
    {
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;

        public ChecklistProgressViewComponent(IRepository<AuditQuestion> auditQuestionRepository,IRepository<ChecklistQuestion> checklistQuestionRepository)
        {
            _checklistQuestionRepository = checklistQuestionRepository;
            _auditQuestionRepository = auditQuestionRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(int? ChecklistSubClauseId,int CLC)
        {

            int CLQ = 0;
            int AQ = 0;
            CLQ =(from clq in await _checklistQuestionRepository.GetAllListAsync()
                  where clq.ChecklistSubClauseId == ChecklistSubClauseId
                  select clq).Count();
            AQ =(from aq in await _auditQuestionRepository.GetAllListAsync()
                 where aq.ChecklistSubClauseId == ChecklistSubClauseId
                 select aq).Count();
            ViewBag.CLQ = CLQ;
            ViewBag.AQ = AQ;
            ViewBag.CLC = CLC;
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
