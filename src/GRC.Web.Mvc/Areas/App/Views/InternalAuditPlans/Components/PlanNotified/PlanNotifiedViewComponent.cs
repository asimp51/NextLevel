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



namespace GRC.Web.Areas.App.Views.InternalAuditPlans.Components.PlanNotified
{
    public class PlanNotifiedViewComponent : GRCViewComponent
    {
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;


        public PlanNotifiedViewComponent(IRepository<InternalAuditPlan> internalAuditPlanRepository, IRepository<InternalAuditActivity> internalAuditActivityRepository)
        {
            _internalAuditActivityRepository = internalAuditActivityRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(int planId = 0)
        {
            var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync(planId);
            int diff = (internalAuditPlan.EndDate.Date - internalAuditPlan.StartDate.Date).Days;
            diff = diff + 1;
            var activities = (from a in await _internalAuditActivityRepository.GetAllListAsync()
                              where a.InternalAuditPlanId == planId
                              select a).ToList();
            var group = activities.GroupBy(c => new { c.DayDate, c.IsFinished }).Select(group => new
            {
                Date = group.Key.DayDate,
                IsFinish = group.Key.IsFinished,
                Count = group.Count()
            });
            bool IsCompleted = false;
            if (diff == group.Count())
            {
                IsCompleted = true;
                //var internalAuditSchedule1 = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.InternalAuditScheduleId);
                //internalAuditSchedule1.Status = 3;

                //await _internalAuditScheduleRepository.InsertOrUpdateAsync(internalAuditSchedule1);
                //var auditor = (from ia in _internalAuditPlanAuditorRepository.GetAll()
                //               where ia.InternalAuditPlanId == input.InternalAuditPlanId
                //               select ia.AuditorId).ToList();
                //var auditteam = (from ia in _internalAuditPlanAuditTeamRepository.GetAll()
                //                 where ia.InternalAuditPlanId == input.InternalAuditPlanId
                //                 select ia.AuditTeamId).ToList();
                //foreach (var itm1 in auditor)
                //{
                //    var user = await UserManager.GetUserByIdAsync(itm1);
                //    //await _userEmailer.(
                //    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "Hello", NotificationSeverity.Info);

                //}
                //foreach (var itm2 in auditteam)
                //{
                //    var user = await UserManager.GetUserByIdAsync(itm2);
                //    //await _userEmailer.(
                //    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "Hello", NotificationSeverity.Info);

                //}
            }

            return View(IsCompleted);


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
