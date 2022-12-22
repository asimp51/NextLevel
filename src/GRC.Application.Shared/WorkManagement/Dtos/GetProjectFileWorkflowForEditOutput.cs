using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectFileWorkflowForEditOutput
    {
		public CreateOrEditProjectFileWorkflowDto ProjectFileWorkflow { get; set; }

		public string UserName { get; set;}

		public string ProjectFileFileName { get; set;}


    }
}