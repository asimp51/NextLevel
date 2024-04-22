using GRC.Common.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Dashboards
{
    public class CreateOrEditDashboardModalViewModel
    {
        public CreateOrEditDashboardDto Dashboard { get; set; }

        public bool IsEditMode => Dashboard.Id.HasValue;
    }
}