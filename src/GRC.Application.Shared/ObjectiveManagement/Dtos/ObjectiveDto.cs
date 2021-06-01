
using System;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class ObjectiveDto : EntityDto
    {
		public string Description { get; set; }

		public bool IsArchieve { get; set; }

		public string Score { get; set; }

		public string ObjectivePeriod { get; set; }


		 public int? ObjectiveLevelId { get; set; }

		 		 public long OrganizationUnitId { get; set; }

		 		 public long UserId { get; set; }

		 		 public int? MonitoringFrequencyId { get; set; }

		 		 public int ProcessId { get; set; }

		 
    }
}