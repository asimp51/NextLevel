
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentUnsafePracticeDto : EntityDto
    {

		 public int? IncidentId { get; set; }

		 		 public int? IncidentUnsafePeopleId { get; set; }

		 
    }
}