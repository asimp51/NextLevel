using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesWeeklyPlans
{
    public class CreateOrEditSalesWeeklyPlanModalViewModel
    {
        public CreateOrEditSalesWeeklyPlanDto SalesWeeklyPlan { get; set; }

        public string UserName { get; set; }

        public List<SalesWeeklyPlanUserLookupTableDto> SalesWeeklyPlanUserList { get; set; }
        public List<SalesAreaDto> SalesArea { get; set; }
        public List<SalesCompanyTypeDto> SalesCompanyType { get; set; }

        public bool IsEditMode => SalesWeeklyPlan.Id.HasValue;
    }
}