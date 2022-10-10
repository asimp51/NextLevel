using GRC.MRM.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TodoAssignees
{
    public class CreateOrEditTodoAssigneeModalViewModel
    {
       public CreateOrEditTodoAssigneeDto TodoAssignee { get; set; }

	   		public string TodolistTitle { get; set;}

		public string UserName { get; set;}


       public List<TodoAssigneeTodolistLookupTableDto> TodoAssigneeTodolistList { get; set;}

public List<TodoAssigneeUserLookupTableDto> TodoAssigneeUserList { get; set;}


	   public bool IsEditMode => TodoAssignee.Id.HasValue;
    }
}