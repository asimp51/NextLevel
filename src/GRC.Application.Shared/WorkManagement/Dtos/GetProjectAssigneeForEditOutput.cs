using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectAssigneeForEditOutput
    {
		public CreateOrEditProjectAssigneeDto ProjectAssignee { get; set; }

		public string ProjectName { get; set;}

		public string UserName { get; set;}


    }
}