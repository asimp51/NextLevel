using GRC.ObjectiveManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.Web.Areas.App.Models.Todolists;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.KeyResults
{
    public class CreateOrEditKeyResultViewModel
    {
       public CreateOrEditKeyResultDto KeyResult { get; set; }

	   		public string UserName { get; set;}
		public int? MasterRecordId { get; set; }
		public int TaskCount { get; set; }
		public string ObjectiveDescription { get; set;}
		public List<GetKeyResultForViewDto> KeyResults { get; set; }

		public CreateOrEditTodolistViewModel Todo { get; set; }

		public IEnumerable<Employee> KeyResultUserList { get; set;}

public List<KeyResultObjectiveLookupTableDto> KeyResultObjectiveList { get; set;}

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

		public List<SelectListItem> TaskStatusList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "New" },
		new SelectListItem { Value = "2", Text = "In Progress" },
		new SelectListItem { Value = "3", Text = "On Hold" },
		new SelectListItem { Value = "4", Text = "Completed" },


	};

		public List<SelectListItem> TaskPriorityList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Low" },
		new SelectListItem { Value = "2", Text = "Medium" },
		new SelectListItem { Value = "3", Text = "High" },


	};

		public bool IsEditMode => KeyResult.Id.HasValue;
    }
}