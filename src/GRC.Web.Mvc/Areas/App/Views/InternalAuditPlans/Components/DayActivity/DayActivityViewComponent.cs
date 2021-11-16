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



namespace GRC.Web.Areas.App.Views.Objectives.Components.DayActivity
{
    public class DayActivityViewComponent : GRCViewComponent
    {
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;


        public DayActivityViewComponent(IRepository<InternalAuditActivity> internalAuditActivityRepository)
        {
            _internalAuditActivityRepository = internalAuditActivityRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(DateTime Startdate, DateTime Enddate,int planId=0,bool IsFooter=false)
        {
            if (!IsFooter)
            {
                var viewModel = ObjectMapper.Map<List<InternalAuditActivityDto>>((from a in await _internalAuditActivityRepository.GetAllListAsync()
                                                                                  where a.InternalAuditPlanId == planId
                                                                                  select a).ToList());
                int diff = (Enddate.Date - Startdate.Date).Days;

                ViewBag.TotalActivities = diff + 1;
                ViewBag.IsFooter = IsFooter;

                return View(viewModel.ToList());
            }
            else
            {
                ViewBag.TotalActivities = 0;
                ViewBag.IsFooter = IsFooter;

                return View(new List<InternalAuditActivityDto>());

            }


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
