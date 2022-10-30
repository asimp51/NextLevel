
using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectTagDto : EntityDto
    {
		public string Tag { get; set; }


		 public int? ProjectId { get; set; }

		 
    }
}