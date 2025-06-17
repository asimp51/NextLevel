using GRC.MRM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using static GRC.MRM.TodolistsAppService;

namespace GRC.Web.Areas.App.Models.Todolists
{
    public class CreateOrEditTodolistViewModel
    {
       public CreateOrEditTodolistDto Todolist { get; set; }
        public List<long?> Users { get; set; }

        public string UserName { get; set;}


       public IEnumerable<Employee> TodolistUserList { get; set;}


	   public bool IsEditMode => Todolist.Id.HasValue;


		public List<SelectListItem> TaskStatus { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "New" },
		new SelectListItem { Value = "2", Text = "In Progress" },
		new SelectListItem { Value = "3", Text = "On Hold" },
		new SelectListItem { Value = "4", Text = "Completed" },
		


	};

        public List<SelectListItem> UsabilityList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "1-Extremely confusing, no logical flow" },
        new SelectListItem { Value = "2", Text = "2-Hard to follow, needs major restructuring" },
        new SelectListItem { Value = "3", Text = "3-Somewhat clear but could be improved" },
        new SelectListItem { Value = "4", Text = "4-Mostly clear and well-structured" },
        new SelectListItem { Value = "5", Text = "5-Exceptionally clear, perfect structure" },

    };

        public List<SelectListItem> PracticalityList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "1-Impossible to apply" },
        new SelectListItem { Value = "2", Text = "2-Very difficult, requires excessive effort" },
        new SelectListItem { Value = "3", Text = "3-Manageable but with challenges" },
        new SelectListItem { Value = "4", Text = "4-Easy to follow with minor adjustments" },
       new SelectListItem { Value = "5", Text = "5-Effortless to implement" },
    };

        public List<SelectListItem> PurposeList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "1-Completely irrelevant" },
        new SelectListItem { Value = "2", Text = "2-Rarely applicable" },
        new SelectListItem { Value = "3", Text = "3-Occasionally useful" },
        new SelectListItem { Value = "4", Text = "4-Frequently relevant" },
        new SelectListItem { Value = "5", Text = "5-Critically important" },
    };

        public List<SelectListItem> TaskPriority { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Low" },
		new SelectListItem { Value = "2", Text = "Medium" },
		new SelectListItem { Value = "3", Text = "High" },
				new SelectListItem { Value = "4", Text = "Urgent" },



	};
	}

    public class TaskStatuses
    {
        public int Id { get; set; }

        public string StatusName { get; set; }
    }

}