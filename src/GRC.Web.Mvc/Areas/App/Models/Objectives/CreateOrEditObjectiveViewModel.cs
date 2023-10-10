using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using GRC.MRM.Dtos;
using GRC.Web.Areas.App.Models.Todolists;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class CreateOrEditObjectiveViewModel
    {
       public CreateOrEditObjectiveDto Objective { get; set; }
        public int? MasterRecordId { get; set; }
        public int? CreatorId { get; set; }

        public string ObjectiveLevelLevelName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName { get; set;}

		public string TblTeamTeamName { get; set;}

        public List<CreateOrEditKeyResultDto> KeyResult { get; set; }
        public CreateOrEditKeyResultDto KeyResultSingle { get; set; }
        public List<int> LinkedCorporateObjective { get; set; }


        public List<ObjectiveObjectiveLevelLookupTableDto> ObjectiveObjectiveLevelList { get; set;}
        public CreateOrEditTodolistViewModel Todo { get; set; }

        public List<ObjectiveOrganizationUnitLookupTableDto> ObjectiveOrganizationUnitList { get; set;}

public IEnumerable<SelectListItem> ObjectiveUserList { get; set;}

public List<ObjectiveTblTeamLookupTableDto> ObjectiveTblTeamList { get; set;}

        public List<ObjectiveObjectiveLevelLookupTableDto> CorporateObjectiveList { get; set; }


        public bool IsEditMode => Objective.Id.HasValue;
    }
}