using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesAreas
{
    public class CreateOrEditSalesAreaModalViewModel
    {
        public CreateOrEditSalesAreaDto SalesArea { get; set; }

        public List<SalesAreaCountryLookupTableDto> CountryList { get; set; }

        public bool IsEditMode => SalesArea.Id.HasValue;
    }

    public class SalesAreaCountryLookupTableDto
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
    }
}