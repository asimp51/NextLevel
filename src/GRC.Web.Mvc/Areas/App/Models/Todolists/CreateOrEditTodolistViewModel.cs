using GRC.MRM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Todolists
{
    public class CreateOrEditTodolistViewModel
    {
       public CreateOrEditTodolistDto Todolist { get; set; }

	   		public string UserName { get; set;}


       public List<TodolistUserLookupTableDto> TodolistUserList { get; set;}


	   public bool IsEditMode => Todolist.Id.HasValue;
    }

    public class TaskStatuses
    {
        public int Id { get; set; }

        public string StatusName { get; set; }
    }

}