
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditObjectiveDto : EntityDto<int?>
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