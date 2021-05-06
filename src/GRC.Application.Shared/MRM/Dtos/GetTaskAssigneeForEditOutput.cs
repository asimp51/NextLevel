using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetTaskAssigneeForEditOutput
    {
		public CreateOrEditTaskAssigneeDto TaskAssignee { get; set; }

		public string UserName { get; set;}

		public string AgendaTaskTaskTitle { get; set;}


    }
}