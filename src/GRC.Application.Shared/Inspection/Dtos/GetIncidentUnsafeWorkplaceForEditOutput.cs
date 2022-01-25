using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentUnsafeWorkplaceForEditOutput
    {
		public CreateOrEditIncidentUnsafeWorkplaceDto IncidentUnsafeWorkplace { get; set; }

		public string IncidentIncidentName { get; set;}

		public string IncidentUnsafeConditionName { get; set;}


    }
}