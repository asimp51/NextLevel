
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.HSE.Dtos
{
    public class CreateOrEditHSEMainDto : EntityDto<int?>
    {

		public DateTime? ReportingPeriod { get; set; }
		public DateTime? ReportingPeriodEnd { get; set; }


		public int? HSESiteId { get; set; }

		public List<HSESubDto> HSESubList { get; set; }

	}
}