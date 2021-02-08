
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentCollaborationDto : EntityDto
    {

		 public int? IncidentId { get; set; }

		 		 public long UserId { get; set; }

		 
    }
}