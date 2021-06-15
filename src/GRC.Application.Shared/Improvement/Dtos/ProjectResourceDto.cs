
using System;
using Abp.Application.Services.Dto;

namespace GRC.Improvement.Dtos
{
    public class ProjectResourceDto : EntityDto
    {

		 public int? ImprovementProjectId { get; set; }

		 		 public int? RequiredResouseId { get; set; }

		 
    }
}