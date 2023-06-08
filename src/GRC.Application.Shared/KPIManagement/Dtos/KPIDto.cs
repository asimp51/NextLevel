using System;
using Abp.Application.Services.Dto;

namespace GRC.KPIManagement.Dtos
{
    public class KPIDto : AuditedEntityDto
    {
        public string KPIName { get; set; }

        public string Description { get; set; }
		public  long? AssignedTo { get; set; }

		public int? Frequency { get; set; }

        public int? Metric { get; set; }

		public string MetricName { get; set; }

		public int Visualization { get; set; }

        public decimal? StartValue { get; set; }

        public decimal? TargetValue { get; set; }

        public int? ThresholdsStart { get; set; }

        public int? ThresholdsEnd { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}