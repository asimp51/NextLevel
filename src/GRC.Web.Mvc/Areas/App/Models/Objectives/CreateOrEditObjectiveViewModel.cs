using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.MRM.Dtos;
using GRC.Web.Areas.App.Models.Todolists;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class CreateOrEditObjectiveViewModel
    {
       public CreateOrEditObjectiveDto Objective { get; set; }

	   		public string ObjectiveLevelLevelName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName { get; set;}

		public string TblTeamTeamName { get; set;}

        public List<CreateOrEditAgendaTaskDto> AgendaTask { get; set; }
        public CreateOrEditAgendaTaskDto AgendaTaskSingle { get; set; }


        public List<ObjectiveObjectiveLevelLookupTableDto> ObjectiveObjectiveLevelList { get; set;}
        public CreateOrEditTodolistViewModel Todo { get; set; }

        public List<ObjectiveOrganizationUnitLookupTableDto> ObjectiveOrganizationUnitList { get; set;}

public List<ObjectiveUserLookupTableDto> ObjectiveUserList { get; set;}

public List<ObjectiveTblTeamLookupTableDto> ObjectiveTblTeamList { get; set;}


	   public bool IsEditMode => Objective.Id.HasValue;
    }
}