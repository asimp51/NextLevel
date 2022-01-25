
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentinjuryNatureDto : EntityDto<int?>
    {

		 public int? InjuryNatureId { get; set; }
		 
		 		 public int? IncidentInjuryId { get; set; }
		 
		 
    }
}