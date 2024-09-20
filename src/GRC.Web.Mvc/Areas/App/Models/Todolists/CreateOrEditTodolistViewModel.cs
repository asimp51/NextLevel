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