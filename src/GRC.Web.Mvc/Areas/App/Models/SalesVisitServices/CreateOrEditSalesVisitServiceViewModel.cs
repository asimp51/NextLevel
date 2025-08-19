using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesVisitServices
{
    public class CreateOrEditSalesVisitServiceModalViewModel
    {
        public CreateOrEditSalesVisitServiceDto SalesVisitService { get; set; }

        public string SalesVisitNotes { get; set; }

        public string SalesServiceName { get; set; }

        public List<SalesVisitServiceSalesVisitLookupTableDto> SalesVisitServiceSalesVisitList { get; set; }

        public List<SalesVisitServiceSalesServiceLookupTableDto> SalesVisitServiceSalesServiceList { get; set; }

        public bool IsEditMode => SalesVisitService.Id.HasValue;
    }
}