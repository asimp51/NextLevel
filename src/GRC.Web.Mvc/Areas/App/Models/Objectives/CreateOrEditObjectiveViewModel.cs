using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class CreateOrEditObjectiveViewModel
    {
       public CreateOrEditObjectiveDto Objective { get; set; }

	   		public string ObjectiveLevelLevelName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName { get; set;}

		public string LTMonitoringFrequencyFrequencyName { get; set;}

		public string LTProcessProcessName { get; set;}


       public List<ObjectiveObjectiveLevelLookupTableDto> ObjectiveObjectiveLevelList { get; set;}

public List<ObjectiveOrganizationUnitLookupTableDto> ObjectiveOrganizationUnitList { get; set;}

public List<ObjectiveUserLookupTableDto> ObjectiveUserList { get; set;}

public List<ObjectiveLTMonitoringFrequencyLookupTableDto> ObjectiveLTMonitoringFrequencyList { get; set;}

public List<ObjectiveLTProcessLookupTableDto> ObjectiveLTProcessList { get; set;}


	   public bool IsEditMode => Objective.Id.HasValue;
    }
}