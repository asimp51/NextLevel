using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentCostForEditOutput
    {
		public CreateOrEditIncidentCostDto IncidentCost { get; set; }

		public string Countrycurrency_name { get; set;}


    }
}