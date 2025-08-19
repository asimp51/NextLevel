using GRC.SalesVisitManager.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesAreas
{
    public class CreateOrEditSalesAreaModalViewModel
    {
        public CreateOrEditSalesAreaDto SalesArea { get; set; }

        public bool IsEditMode => SalesArea.Id.HasValue;
    }
}