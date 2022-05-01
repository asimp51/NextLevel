
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentCostDto : EntityDto
    {
		public decimal? WorkerRate { get; set; }

		public decimal? SupervisorRate { get; set; }

		public decimal? ManagerRate { get; set; }

		public decimal? ExecutiveManagement { get; set; }

		public bool IsActive { get; set; }


		 public int? CountryId { get; set; }

		 
    }
}