using GRC.MRM.Dtos;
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
	}
}