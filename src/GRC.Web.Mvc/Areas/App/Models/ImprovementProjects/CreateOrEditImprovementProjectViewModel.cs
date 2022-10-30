using GRC.Improvement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.LookUps.Dtos;
using GRC.MRM.Dtos;
using GRC.Web.Areas.App.Models.Todolists;

namespace GRC.Web.Areas.App.Models.ImprovementProjects
{
    public class CreateOrEditImprovementProjectViewModel
    {
       public CreateOrEditImprovementProjectDto ImprovementProject { get; set; }
		public int? MasterRecordId { get; set; }

		public string TblTeamTeamName { get; set;}

		public string UserName { get; set;}

		public string UserName2 { get; set;}

		public string ManagerName { get; set; }
		public string ApproverName { get; set; }
		public string DepartmentName { get; set; }
	
		public string OrganizationUnitDisplayName { get; set;}

		public string UserName3 { get; set;}

		public string ProjectTypeName { get; set;}

		public string ProjectSubTypeName { get; set;}


       public List<ImprovementProjectTblTeamLookupTableDto> ImprovementProjectTblTeamList { get; set;}

public List<ImprovementProjectUserLookupTableDto> ImprovementProjectUserList { get; set;}

public List<ImprovementProjectOrganizationUnitLookupTableDto> ImprovementProjectOrganizationUnitList { get; set;}

public List<ImprovementProjectProjectTypeLookupTableDto> ImprovementProjectProjectTypeList { get; set;}

public List<ImprovementProjectProjectSubTypeLookupTableDto> ImprovementProjectProjectSubTypeList { get; set;}

		public List<ProjectGoalGoalLookupTableDto> ProjectGoalGoalList { get; set; }
		public List<GoalDto> GoalList { get; set; }
		public  CreateOrEditProjectBudgetDto ProjectBudget { get; set; }
		public List<CreateOrEditProjectBudgetDto> ProjectBudgetList { get; set; }
		public List<CreateOrEditAgendaTaskDto> TaskList { get; set; }

		public CreateOrEditTodolistViewModel Todo { get; set; }

		public List<CreateOrEditTodolistDto> TodoList { get; set; }


		public CreateOrEditAgendaTaskDto TaskSingle { get; set; }

		public List<RequiredResouseDto> RequiredResouseList{ get; set; }

		public bool IsEditMode => ImprovementProject.Id.HasValue;

		public List<Days> Days { get; private set; } = new List<Days>
	{
		new Days { id ="Monday" , name = "Monday" },
		new Days { id ="Tuesday" , name = "Tuesday" },
		new Days { id ="Wednesday" , name = "Wednesday" },
		new Days { id ="Thursday" , name = "Thursday" },
		new Days { id ="Friday" , name = "Friday" },
		new Days { id = "Saturday", name = "Saturday" },
		new Days { id = "Sunday", name = "Sunday" },


	};

	}
	public class Days
	{

		public string name { get; set; }


		public string id { get; set; }


		

	}
}