
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentAssaultDto : EntityDto
    {

		 public long? UserId { get; set; }

		 		 public long? OrganizationUnitId { get; set; }

		 		 public int? IncidentId { get; set; }

		 
    }
}