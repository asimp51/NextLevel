//using Abp.Domain.Repositories;
//using GRC.Web.Views;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Linq.Dynamic.Core;
//using GRC.InternalAudit;
//using GRC.InternalAudit.Dtos;
//using PowerfulExtensions.Linq;
//using GRC.QMS.InternalAudit.Question;

//namespace GRC.Web.Areas.App.Views.InternalAuditPlans.Components.ChecklistProgress
//{
//    public class ChecklistProgressViewComponent : GRCViewComponent
//    {
//        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
//        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
//        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
//        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
//        public ChecklistProgressViewComponent(IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository,IRepository<ChecklistSubClause> checklistSubClauseRepository,IRepository<AuditQuestion> auditQuestionRepository,IRepository<ChecklistQuestion> checklistQuestionRepository)
//        {
//            _checklistQuestionRepository = checklistQuestionRepository;
//            _auditQuestionRepository = auditQuestionRepository;
//            _checklistSubClauseRepository = checklistSubClauseRepository;
//            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
//        }


//        public async Task<IViewComponentResult> InvokeAsync(int? ChecklistSubClauseId,int CLC,bool isProcess,int OrganizationProcessId,int InternalAuditPlanChecklistId, bool isOverall)
//        {

//            int CLQ = 0;
//            int AQ = 0;
//            if (!isProcess)
//            {
//                CLQ = (from clq in await _checklistQuestionRepository.GetAllListAsync()
//                       where clq.ChecklistSubClauseId == ChecklistSubClauseId
//                       select clq).Count();
//                AQ = (from aq in await _auditQuestionRepository.GetAllListAsync()
//                      where aq.ChecklistSubClauseId == ChecklistSubClauseId
//                      && aq.InternalAuditPlanChecklistId== InternalAuditPlanChecklistId
//                      select aq).Count();
//            }
//            else
//            {
//                CLQ = (from clr in await _checklistQuestionOrganizationProcessRepository.GetAllListAsync()
//                 join clq in await _checklistQuestionRepository.GetAllListAsync() on clr.ChecklistQuestionId equals clq.Id
//                 join cls in await _checklistSubClauseRepository.GetAllListAsync() on clq.ChecklistSubClauseId equals cls.Id
//                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
//                 select clq).Count();
//                AQ = (from aq in await _auditQuestionRepository.GetAllListAsync()
//                      where aq.ChecklistSubClauseId == ChecklistSubClauseId && aq.InternalAuditPlanChecklistId== InternalAuditPlanChecklistId && aq.OrganizationProessId== OrganizationProcessId
//                      select aq).Count();
//            }
//            ViewBag.CLQ = CLQ;
//            ViewBag.AQ = AQ;
//            ViewBag.CLC = CLC;
//            ViewBag.Overall = isOverall;

//            return View();
            

//        }
//    //    public class LambdaEqualityComparer<TSource, TDest> :
//    //IEqualityComparer<TSource>
//    //    {
//    //        private Func<TSource, TDest> _selector;

//    //        public LambdaEqualityComparer(Func<TSource, TDest> selector)
//    //        {
//    //            _selector = selector;
//    //        }

//    //        public bool Equals(TSource obj, TSource other)
//    //        {
//    //            return _selector(obj).Equals(_selector(other));
//    //        }

//    //        public int GetHashCode(TSource obj)
//    //        {
//    //            return _selector(obj).GetHashCode();
//    //        }
//    //    }

//    //    public static IEnumerable<TSource> Distinct<TSource, TCompare>(
//    //this IEnumerable<TSource> source, Func<TSource, TCompare> selector)
//    //    {
//    //        return source.Distinct(new LambdaEqualityComparer<TSource, TCompare>(selector));
//    //    }
//        //public static IEnumerable<TSource> DistinctBy<TSource, TKey>
//        //  (this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
//        //{
//        //    HashSet<TKey> seenKeys = new HashSet<TKey>();
//        //    foreach (TSource element in source)
//        //    {
//        //        if (seenKeys.Add(keySelector(element)))
//        //        {
//        //            yield return element;
//        //        }
//        //    }
//        //}
//    }

  
//}
