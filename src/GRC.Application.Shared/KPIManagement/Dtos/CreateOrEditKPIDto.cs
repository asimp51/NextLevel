using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.KPIManagement.Dtos
{
    public class CreateOrEditKPIDto : EntityDto<int?>
    {

        [Required]
        public string KPIName { get; set; }

        public string Description { get; set; }

        public int? Frequency { get; set; }

        public int? Metric { get; set; }
		public  string MetricName { get; set; }

        public  int? Perspective { get; set; }

        public int Visualization { get; set; }

        public decimal? StartValue { get; set; }
		public decimal? DataValue { get; set; }
		public  long? AssignedTo { get; set; }
		public string AssignedTos { get; set; }
		public long[] AssignedTosList { get; set; }
		public virtual int? Status { get; set; }

		public decimal? TargetValue { get; set; }

        public virtual decimal? RAG01 { get; set; }

        public virtual decimal? RAG02 { get; set; }
        public virtual decimal? RAG03 { get; set; }

        public virtual decimal? RAG04 { get; set; }
        public virtual int? CalculatedBy { get; set; }

        public long? OrganizationUnitId { get; set; }

		public virtual int? KPICategoryId { get; set; }
		public virtual int? Direction { get; set; }
		public virtual int? Aggregated { get; set; }
		public virtual bool IsCalculatedTarget { get; set; }

		public virtual string Formula { get; set; }
		public int[] WorkingDaysList { get; set; }
		public string WorkingDays { get; set; }
        public decimal ThresholdsStart { get; set; }
        public decimal ThresholdsEnd { get; set; }
    }
}