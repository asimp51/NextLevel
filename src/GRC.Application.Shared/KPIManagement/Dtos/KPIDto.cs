using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Application.Services.Dto;

namespace GRC.KPIManagement.Dtos
{
    public class KPIDto : AuditedEntityDto
    {
        public string KPIName { get; set; }

        public string Description { get; set; }
		public  long? AssignedTo { get; set; }
		public string AssignedTos { get; set; }
        public decimal? CurrentValue { get; set; }
        public decimal? PreviousValue { get; set; }
        public decimal? ProgressPercentage { get; set; }

        
        public decimal? TrendValue { get; set; }
        public decimal? TrendPercentage { get; set; }
        public int? Frequency { get; set; }
        public string FrequencyName { get; set; }
        
        public string DirectionName { get; set; }

        public virtual int? Status { get; set; }

		public int? Metric { get; set; }

		public string MetricName { get; set; }

		public int Visualization { get; set; }

        public decimal? StartValue { get; set; }

        public decimal? TargetValue { get; set; }

        public int? ThresholdsStart { get; set; }

        public int? ThresholdsEnd { get; set; }

        public long? OrganizationUnitId { get; set; }
		public virtual int? KPICategoryId { get; set; }
		public virtual int? Direction { get; set; }
		public virtual int? Aggregated { get; set; }
		public virtual int? IsCalculatedTarget { get; set; }


        public virtual decimal? RAG01 { get; set; }

        public virtual decimal? RAG02 { get; set; }
        public virtual decimal? RAG03 { get; set; }
        public virtual string WorkingDays { get; set; }

        public virtual decimal? RAG04 { get; set; }
        public virtual string Formula { get; set; }
        public List<KPIEntryDto> KPIEntries { get; set; }

    }
}