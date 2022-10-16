
using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectDependencyDto : EntityDto
    {
		public int? Type { get; set; }

		public string Dependency { get; set; }


		 public int? ProjectId { get; set; }

		 
    }
}