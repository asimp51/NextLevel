
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditObjectiveDto : EntityDto<int?>
    {

		public int ObjectiveLevelId { get; set; }
		
		
		public long DepartmentId { get; set; }
		
		
		public int ProcessId { get; set; }
		
		
		public int Responsibility { get; set; }
		
		
		public string Description { get; set; }
		
		
		public int MonitoringId { get; set; }
		
		

    }
}