using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.SalesWeeklyPlans
{
    public class SalesWeeklyPlansViewModel
    {
        public string FilterText { get; set; }

        public List<SalesTeamLookupDto> SalesPersonsList { get; set; }
        public List<SalesTeamLookupDto> SalesTeamsList { get; set; }
        public List<SalesTeamLookupDto> AllSalesTeamsList { get; set; }
        public List<SalesAreaDto> SalesAreaList { get; set; }
        public List<SalesCompanyTypeDto> BusinessSectorList { get; set; }
    }
}