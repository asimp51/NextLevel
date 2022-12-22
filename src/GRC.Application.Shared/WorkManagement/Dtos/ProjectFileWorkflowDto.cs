
using System;
using Abp.Application.Services.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectFileWorkflowDto : EntityDto
    {
		public string Comment { get; set; }

		public int? Status { get; set; }


		 public long? UserId { get; set; }

		 		 public int? ProjectFileId { get; set; }

		 
    }
}