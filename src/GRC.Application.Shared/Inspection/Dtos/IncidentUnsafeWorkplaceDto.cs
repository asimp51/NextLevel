
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentUnsafeWorkplaceDto : EntityDto
    {

		 public int? IncidentId { get; set; }

		 		 public int? IncidentUnsafeConditionId { get; set; }

		 
    }
}