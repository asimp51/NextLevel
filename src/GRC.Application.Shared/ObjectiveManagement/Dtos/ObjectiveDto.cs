
using System;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class ObjectiveDto : EntityDto
    {
		public String ObjectiveLevelId { get; set; }

		public string DepartmentId { get; set; }

		public string ProcessId { get; set; }

		public string Responsibility { get; set; }

		public string Description { get; set; }

		public string MonitoringId { get; set; }



    }
}