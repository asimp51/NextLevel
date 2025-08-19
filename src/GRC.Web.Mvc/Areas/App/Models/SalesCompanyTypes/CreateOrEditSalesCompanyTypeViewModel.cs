using GRC.SalesVisitManager.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesCompanyTypes
{
    public class CreateOrEditSalesCompanyTypeModalViewModel
    {
        public CreateOrEditSalesCompanyTypeDto SalesCompanyType { get; set; }

        public bool IsEditMode => SalesCompanyType.Id.HasValue;
    }
}