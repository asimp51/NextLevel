using GRC.MRM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TaskDependencies
{
    public class CreateOrEditTaskDependencyModalViewModel
    {
       public CreateOrEditTaskDependencyDto TaskDependency { get; set; }

	   		public string TodolistTitle { get; set;}


       public List<TaskDependencyTodolistLookupTableDto> TaskDependencyTodolistList { get; set;}


	   public bool IsEditMode => TaskDependency.Id.HasValue;
    }
}