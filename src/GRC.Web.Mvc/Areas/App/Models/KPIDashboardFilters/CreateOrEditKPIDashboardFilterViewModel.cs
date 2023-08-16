using GRC.KPIManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.KPIDashboardFilters
{
    public class CreateOrEditKPIDashboardFilterModalViewModel
    {
        public CreateOrEditKPIDashboardFilterDto KPIDashboardFilter { get; set; }

        public bool IsEditMode => KPIDashboardFilter.Id.HasValue;
    }
}