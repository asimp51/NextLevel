
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskDto : EntityDto
    {
		public string Title { get; set; }

		public string Description { get; set; }

		public int? RiskType { get; set; }

		public int? RiskScope { get; set; }

		public DateTime? DueDate { get; set; }


		 public long? OrganizationUnitId { get; set; }

		 
    }
}