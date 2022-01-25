
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentInjusryBodyPartDto : EntityDto<int?>
    {

		 public int? IncidentInjuryId { get; set; }
		 
		 		 public int? BodyPartId { get; set; }
		 
		 
    }
}