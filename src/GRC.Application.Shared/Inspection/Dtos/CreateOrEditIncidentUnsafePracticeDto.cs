
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentUnsafePracticeDto : EntityDto<int?>
    {

		 public int? IncidentId { get; set; }
		 
		 		 public int? IncidentUnsafePeopleId { get; set; }
		 
		 
    }
}