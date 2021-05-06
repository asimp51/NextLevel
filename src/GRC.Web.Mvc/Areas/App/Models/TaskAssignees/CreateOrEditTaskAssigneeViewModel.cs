using GRC.MRM.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TaskAssignees
{
    public class CreateOrEditTaskAssigneeModalViewModel
    {
       public CreateOrEditTaskAssigneeDto TaskAssignee { get; set; }

	   		public string UserName { get; set;}

		public string AgendaTaskTaskTitle { get; set;}


       public List<TaskAssigneeUserLookupTableDto> TaskAssigneeUserList { get; set;}

public List<TaskAssigneeAgendaTaskLookupTableDto> TaskAssigneeAgendaTaskList { get; set;}


	   public bool IsEditMode => TaskAssignee.Id.HasValue;
    }
}