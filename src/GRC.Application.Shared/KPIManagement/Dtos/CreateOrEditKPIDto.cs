using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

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


		public int Visualization { get; set; }

        public decimal? StartValue { get; set; }
		public decimal? DataValue { get; set; }
		public  long? AssignedTo { get; set; }

		public decimal? TargetValue { get; set; }

        public int? ThresholdsStart { get; set; }

        public int? ThresholdsEnd { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}