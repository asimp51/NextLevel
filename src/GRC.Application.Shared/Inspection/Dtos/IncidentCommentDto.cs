
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentCommentDto : EntityDto
    {
		public string Comments { get; set; }


		 public int IncidentId { get; set; }

		 
    }
}