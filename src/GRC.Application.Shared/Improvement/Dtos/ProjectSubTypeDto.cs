
using System;
using Abp.Application.Services.Dto;

namespace GRC.Improvement.Dtos
{
    public class ProjectSubTypeDto : EntityDto
    {
		public string Name { get; set; }


		 public int? ProjectTypeId { get; set; }

		 
    }
}