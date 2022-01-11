using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentOtherCostForEditOutput
    {
		public CreateOrEditIncidentOtherCostDto IncidentOtherCost { get; set; }

		public string IncidentCostHeadHeadName { get; set;}


    }
}