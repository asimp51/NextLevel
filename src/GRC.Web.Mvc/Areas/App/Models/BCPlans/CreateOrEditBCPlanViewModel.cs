using GRC.BCM.Dtos;
using GRC.MRM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCPlans
{
    public class CreateOrEditBCPlanModalViewModel
    {
        public CreateOrEditBCPlanDto BCPlan { get; set; }

        public string TblTeamTeamName { get; set; }

        public string BCRevoveryStrategyTitle { get; set; }

        public string BIProcessTitle { get; set; }

        public List<BCPlanTblTeamLookupTableDto> BCPlanTblTeamList { get; set; }

        public List<BCPlanBCRevoveryStrategyLookupTableDto> BCPlanBCRevoveryStrategyList { get; set; }

        public List<BCPlanBIProcessLookupTableDto> BCPlanBIProcessList { get; set; }

        public List<BCPlanBIProcessGroupedLookupTableDto> BCPlanBIProcessGroupedList { get; set; }

        public IEnumerable<Employee> UserList { get; set; }

        public List<BCPlanVendorLookupTableDto> BCPlanVendorList { get; set; }

        public bool IsEditMode => BCPlan.Id.HasValue;
    }
}