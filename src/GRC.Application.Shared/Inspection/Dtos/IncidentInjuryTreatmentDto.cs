
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentInjuryTreatmentDto : EntityDto
    {

		 public int? IncidentInjuryId { get; set; }

		 		 public int? IncidentTreatmentId { get; set; }

		 
    }
}