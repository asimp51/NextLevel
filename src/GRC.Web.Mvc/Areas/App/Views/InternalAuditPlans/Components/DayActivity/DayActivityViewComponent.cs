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



namespace GRC.Web.Areas.App.Views.InternalAuditPlans.Components.DayActivity
{
    public class DayActivityViewComponent : GRCViewComponent
    {
        // NO database repository needed - data comes from JavaScript activitiesArray
        public DayActivityViewComponent()
        {
        }


        public IViewComponentResult Invoke(DateTime Startdate, DateTime Enddate)
        {
            // NO database query - just calculate total days and render empty UI
            // JavaScript will populate activity data from activitiesArray
            int diff = (Enddate.Date - Startdate.Date).Days;

            ViewBag.TotalActivities = diff + 1;
            ViewBag.StartDate = Startdate;

            // Return empty model - JavaScript populates data from activitiesArray
            return View(new List<InternalAuditActivityDto>());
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
