using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using GRC.MRM.Dtos;
using GRC.Web.Areas.App.Models.Todolists;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MultiTenancy.Dto;
using DevExpress.XtraRichEdit.Fields;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class CreateOrEditObjectiveViewModel
    {

        public TenantEditStrategyDto TenantStrategy { get; set; }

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

        public List<SelectListItem> LookAhead { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "1 Year" },
        new SelectListItem { Value = "2", Text = "2 Years" },
        new SelectListItem { Value = "3", Text = "3 Years" },
        new SelectListItem { Value = "4", Text = "4 Years" },
        new SelectListItem { Value = "5", Text = "5 Years" },
        new SelectListItem { Value = "6", Text = "6 Years" },
        new SelectListItem { Value = "7", Text = "7 Years"},
        new SelectListItem { Value = "8", Text = "8 Years" },
        new SelectListItem { Value = "9", Text = "9 Years" },
        new SelectListItem { Value = "10", Text = "10 Years" },
        new SelectListItem { Value = "11", Text = "11 Years" },
        new SelectListItem { Value = "12", Text = "12 Years" },
        new SelectListItem { Value = "13", Text = "13 Years" },
        new SelectListItem { Value = "14", Text = "14 Years" },
        new SelectListItem { Value = "15", Text = "15 Years" },
       

    };

        public bool IsEditMode => Objective.Id.HasValue;
    }
}