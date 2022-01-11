
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidendSubCostDto : EntityDto
    {
		public int? Who { get; set; }

		public int? HowMany { get; set; }

		public int? HowLong { get; set; }


		 public int? IncidentCostHeadId { get; set; }

		 
    }
}