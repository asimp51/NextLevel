using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesCompanies
{
    public class CreateOrEditSalesCompanyModalViewModel
    {
        public CreateOrEditSalesCompanyDto SalesCompany { get; set; }

        public string SalesAreaName { get; set; }

        public string SalesCompanyTypeName { get; set; }

        public List<SalesCompanySalesAreaLookupTableDto> SalesCompanySalesAreaList { get; set; }

        public List<SalesCompanySalesCompanyTypeLookupTableDto> SalesCompanySalesCompanyTypeList { get; set; }

        public List<SalesCompanyCountryLookupDto> CountryList { get; set; }

        public bool IsEditMode => SalesCompany.Id.HasValue;
    }

    public class SalesCompanyCountryLookupDto
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
    }
}