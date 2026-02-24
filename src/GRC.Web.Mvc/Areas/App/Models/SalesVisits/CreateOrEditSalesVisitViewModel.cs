using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Inpection.Dtos;
using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;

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
        public List<SalesServiceDto> SalesServices { get; set; }
        public List<SalesAreaDto> SalesArea { get; set; }
        public List<SalesVisitDto> VisitType { get; set; }
        public string SelectedServiceIdsJson { get; set; }
        public int? SelectedSalesAreaId { get; set; }
        public int? CurrentCompanyPipelineStatus { get; set; }
        public List<CurrencyDto> Currencies { get; set; }
    }
}