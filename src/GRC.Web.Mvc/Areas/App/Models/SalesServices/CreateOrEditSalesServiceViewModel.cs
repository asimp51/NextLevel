using GRC.SalesVisitManager.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesServices
{
    public class CreateOrEditSalesServiceModalViewModel
    {
        public CreateOrEditSalesServiceDto SalesService { get; set; }

        public bool IsEditMode => SalesService.Id.HasValue;
    }
}