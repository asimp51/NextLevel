using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesWeeklyPlanItems
{
    public class CreateOrEditSalesWeeklyPlanItemModalViewModel
    {
        public CreateOrEditSalesWeeklyPlanItemDto SalesWeeklyPlanItem { get; set; }

        public string SalesVisitNotes { get; set; }

        public string SalesWeeklyPlanNotes { get; set; }

        public string SalesCompanyName { get; set; }

        public List<SalesWeeklyPlanItemSalesVisitLookupTableDto> SalesWeeklyPlanItemSalesVisitList { get; set; }

        public List<SalesWeeklyPlanItemSalesWeeklyPlanLookupTableDto> SalesWeeklyPlanItemSalesWeeklyPlanList { get; set; }

        public List<SalesWeeklyPlanItemSalesCompanyLookupTableDto> SalesWeeklyPlanItemSalesCompanyList { get; set; }

        public bool IsEditMode => SalesWeeklyPlanItem.Id.HasValue;
    }
}