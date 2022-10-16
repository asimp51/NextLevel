using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectDependencyForEditOutput
    {
		public CreateOrEditProjectDependencyDto ProjectDependency { get; set; }

		public string ProjectName { get; set;}


    }
}