
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentInjuryTreatmentDto : EntityDto<int?>
    {

		 public int? IncidentInjuryId { get; set; }
		 
		 		 public int? IncidentTreatmentId { get; set; }
		 
		 
    }
}