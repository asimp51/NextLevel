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
using GRC.QMS.InternalAudit.Question;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using GRC.QMS.InternalAudit.Question.Dtos;

namespace GRC.Web.Areas.App.Views.InternalAuditPlans.Components.AuditQuestionProfile
{
    public class AuditQuestionProfileViewComponent : GRCViewComponent
    {
        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;

        public AuditQuestionProfileViewComponent(IInternalAuditPlansAppService internalAuditPlansAppService)
        {
            _internalAuditPlansAppService = internalAuditPlansAppService;
        }


        public async Task<IViewComponentResult> InvokeAsync(int? Id,int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool IsProcess , int? OrganizationProcessId)
        {
            CreateOrEditAuditQuestionDto AuditQ = new CreateOrEditAuditQuestionDto();
            AuditQ = await _internalAuditPlansAppService.AuditQuestionProfile(Id,ChecklistSubClauseId, InternalAuditPlanChecklistId, IsProcess, OrganizationProcessId);


            //if (!IsProcess)
            //{
            //     AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>(( from aq in await _auditQuestionRepository.GetAllListAsync()
            //                                                                 where aq.Id == Id && aq.ChecklistSubClauseId == ChecklistSubClauseId && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
            //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
            //}
            //else
            //{
            //    AuditQ = (from aq in await _auditQuestionRepository.GetAllListAsync()
            //              where aq.Id == Id
            //              && aq.ChecklistSubClauseId == ChecklistSubClauseId
            //             && aq.OrganizationProessId == OrganizationProcessId
            //             && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
            //              select new CreateOrEditAuditQuestionDto
            //              {
            //                  Id = aq.Id,
            //                  Description = aq.Description,
            //                  FindingId = aq.FindingId,
            //                  ReportFinding = aq.ReportFinding,
            //                  FilePath = aq.FilePath,
            //                  QuestionId = aq.QuestionId,
            //                  InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
            //                  ChecklistSubClauseId = aq.ChecklistSubClauseId,
            //                  OrganizationProessId = aq.OrganizationProessId,
            //                  CreatorUserId = aq.CreatorUserId,
            //                  LastModifierUserId = aq.LastModifierUserId
            //              }).FirstOrDefault() ;
            //}
            return View(AuditQ);
            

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
