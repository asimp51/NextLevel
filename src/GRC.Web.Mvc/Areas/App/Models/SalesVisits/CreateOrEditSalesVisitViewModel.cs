using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesVisits
{
    public class CreateOrEditSalesVisitModalViewModel
    {
        public CreateOrEditSalesVisitDto SalesVisit { get; set; }

        public string UserName { get; set; }

        public string SalesCompanyName { get; set; }

        public List<SalesVisitUserLookupTableDto> SalesVisitUserList { get; set; }

        public List<SalesVisitSalesCompanyLookupTableDto> SalesVisitSalesCompanyList { get; set; }

        public bool IsEditMode => SalesVisit.Id.HasValue;
    }
}