
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using System.Collections.Generic;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidendSubCostDto : EntityDto<int?>
    {

		public int? Who { get; set; }
		
		
		public int? HowMany { get; set; }
		
		
		public int? HowLong { get; set; }

		public virtual string Duration { get; set; }
		public virtual string Second { get; set; }
		public int? IncidentCostHeadId { get; set; }

		



	}
}