using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using GRC.MRM.Dtos;
using GRC.Web.Areas.App.Models.Todolists;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MultiTenancy.Dto;
using DevExpress.XtraRichEdit.Fields;
using GRC.LookUps.Dtos;
using GRC.Web.Areas.App.Models.ImprovementProjects;
using System.Threading.Tasks;
using GRC.RiskManagement.Dtos;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class CreateOrEditObjectiveViewModel
    {
        public List<Days> Days { get; private set; } = new List<Days>
    {
        new Days { id ="1" , name = "Monday" },
        new Days { id ="2" , name = "Tuesday" },
        new Days { id ="3" , name = "Wednesday" },
        new Days { id ="4" , name = "Thursday" },
        new Days { id ="5" , name = "Friday" },
        new Days { id = "6", name = "Saturday" },
        new Days { id = "7", name = "Sunday" },


    };

        public TenantEditStrategyDto TenantStrategy { get; set; }
        public IEnumerable<Employee> KeyResultUserList { get; set; }
        public string ObjectiveDescription { get; set; }
        public WeekdayDto[] WorkingDays { get; set; }
        public  int? ProjectId { get; set; }


        public CreateOrEditObjectiveDto Objective { get; set; }
        public int? MasterRecordId { get; set; }
        public int? CreatorId { get; set; }
        public int? SpaceId { get; set; }

        public string ObjectiveLevelLevelName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName { get; set;}

		public string TblTeamTeamName { get; set;}
        public List<GetObjectiveForViewDto> KeyResults { get; set; }

        public List<CreateOrEditObjectiveDto> KeyResult { get; set; }
        public CreateOrEditObjectiveDto KeyResultSingle { get; set; }
        public List<int> LinkedCorporateObjective { get; set; }

        
           public List<ObjectiveObjectiveLevelLookupTableDto> ObjectiveProjectList { get; set; }

        public List<ObjectiveObjectiveLevelLookupTableDto> ObjectiveObjectiveLevelList { get; set;}
        public IEnumerable<SelectListItem> StrategyList { get; set; }
        public List<ObjectiveObjectiveLevelLookupTableDto> SpaceList { get; set; }

        public CreateOrEditTodolistViewModel Todo { get; set; }

        public IEnumerable<SelectListItem> ObjectiveOrganizationUnitList { get; set;}

public IEnumerable<Employee> ObjectiveUserList { get; set;}

public List<ObjectiveTblTeamLookupTableDto> ObjectiveTblTeamList { get; set;}

        public List<ObjectiveObjectiveLevelLookupTableDto> CorporateObjectiveList { get; set; }

        public List<RiskOrganizationUnitLookupTableDto> ContextOrganizationUnitList { get; set; }

        public IEnumerable<SelectListItem> StrategyHubOrganizationUnitList { get; set; }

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
        private static SelectListGroup Percent { get; } = new SelectListGroup() { Name = "Percent" };
        private static SelectListGroup Currency { get; } = new SelectListGroup() { Name = "Currency" };
        private static SelectListGroup Units { get; } = new SelectListGroup() { Name = "Units" };

        public List<SelectListItem> ResultTypeList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "%", Group = Percent },
        new SelectListItem { Value = "2", Text = "$", Group = Currency },
        new SelectListItem { Value = "3", Text = "€", Group = Currency },
        new SelectListItem { Value = "4", Text = "£", Group = Currency },
        new SelectListItem { Value = "5", Text = "¥", Group = Currency },
        new SelectListItem { Value = "6", Text = "USD", Group = Currency },
        new SelectListItem { Value = "7", Text = "EUR", Group = Currency},
        new SelectListItem { Value = "8", Text = "GBP", Group = Currency },
        new SelectListItem { Value = "9", Text = "dollars", Group = Currency },
        new SelectListItem { Value = "10", Text = "euros", Group = Currency },
        new SelectListItem { Value = "11", Text = "pounds", Group = Currency },
        new SelectListItem { Value = "12", Text = "answers", Group = Units },
        new SelectListItem { Value = "13", Text = "articles", Group = Units },
        new SelectListItem { Value = "14", Text = "clients", Group = Units },
        new SelectListItem { Value = "15", Text = "items", Group = Units },
        new SelectListItem { Value = "16", Text = "meetings#", Group = Units },
        new SelectListItem { Value = "17", Text = "NPS", Group = Units },
        new SelectListItem { Value = "18", Text = "people", Group = Units },
        new SelectListItem { Value = "19", Text = "persons", Group = Units },
        new SelectListItem { Value = "20", Text = "posts", Group = Units },
        new SelectListItem { Value = "21", Text = "projects", Group = Units },
        new SelectListItem { Value = "22", Text = "signups", Group = Units },
        new SelectListItem { Value = "23", Text = "trials", Group = Units },
        new SelectListItem { Value = "24", Text = "visitors", Group = Units },
                new SelectListItem { Value = "25", Text = "Other"},

    };
        public bool IsEditMode => Objective.Id.HasValue;
    }
}