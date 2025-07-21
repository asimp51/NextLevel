using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Todolists
{
    public class TodolistsViewModel
    {
		public string FilterText { get; set; }
		public string Title { get; set; }

		public string Description { get; set; }

		public DateTime DueDate { get; set; }

		public int TaskId { get; set; }

		public int Progress { get; set; }

		public bool IsCompleted { get; set; }

		public List<TodolistUserLookupTableDto> TodolistUserList { get; set; }

		public long? AssignedTo { get; set; }
		
		public bool IsUserManager { get; set; }
		public List<SelectListItem> TaskStatus { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "New" },
		new SelectListItem { Value = "2", Text = "In Progress" },
		new SelectListItem { Value = "3", Text = "On Hold" },
		new SelectListItem { Value = "4", Text = "Completed" },
        new SelectListItem { Value = "5", Text = "Overdue" },

        


    };

		public List<SelectListItem> TaskPriority { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Low" },
		new SelectListItem { Value = "2", Text = "Medium" },
		new SelectListItem { Value = "3", Text = "High" },
        new SelectListItem { Value = "4", Text = "Urgent" },



    };
	}
}