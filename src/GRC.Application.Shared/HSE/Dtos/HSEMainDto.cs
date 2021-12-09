
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Dtos
{
    public class HSEMainDto : EntityDto
    {
		public DateTime? ReportingPeriod { get; set; }


		 public int? HSESiteId { get; set; }

        public  DateTime? ReportingPeriodEnd { get; set; }

    }
}