using Abp.Localization;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.Status
{
   public enum ModuleSection
        {
        //[AbpDisplayName(MyConsts.LocalizationSourceName, "OrderByOptions.Default")]
        //Default,
        //[AbpDisplayName(MyConsts.LocalizationSourceName, "OrderByOptions.PriceLowToHigh")]
        //PriceLowToHigh,
        //[AbpDisplayName(MyConsts.LocalizationSourceName, "OrderByOptions.PriceHighToLow")]
        //PriceHighToLow,
        //[AbpDisplayName(MyConsts.LocalizationSourceName, "OrderByOptions.MostRecent")]
        //MostRecent
            ManagementReview = 1,
            Objective = 2,
            KeyResult = 3,
            Improvement=4,
            Document=6,
            Checklist=5
    }

    public enum AuditStatus
    {
     //   [AbpDisplayName(..LocalizationSourceName, "OrderByOptions.Default")]
        //Default,
        //[AbpDisplayName(MyConsts.LocalizationSourceName, "OrderByOptions.PriceLowToHigh")]
        //PriceLowToHigh,
        //[AbpDisplayName(MyConsts.LocalizationSourceName, "OrderByOptions.PriceHighToLow")]
        //PriceHighToLow,
        //[AbpDisplayName(MyConsts.LocalizationSourceName, "OrderByOptions.MostRecent")]
        //MostRecent
        New = 1,
        InProgress = 2,
        Cancelled = 3,
       

    }

}
