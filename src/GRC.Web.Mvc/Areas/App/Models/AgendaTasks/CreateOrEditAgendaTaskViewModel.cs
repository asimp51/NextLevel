using GRC.MRM.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.Web.Areas.App.Models.Todolists;

namespace GRC.Web.Areas.App.Models.AgendaTasks
{
    public class CreateOrEditAgendaTaskModalViewModel
    {
       public CreateOrEditAgendaTaskDto AgendaTask { get; set; }

	   		public string AgendaMinuteNotes { get; set;}

		public string UserName { get; set;}


       public List<AgendaTaskAgendaMinuteLookupTableDto> AgendaTaskAgendaMinuteList { get; set;}

public List<AgendaTaskUserLookupTableDto> AgendaTaskUserList { get; set;}

        public List<TodolistsViewModel> Todolist { get; set; }

        public bool IsEditMode => AgendaTask.Id.HasValue;
    }
}