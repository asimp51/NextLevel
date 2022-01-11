
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentCostHeadDto : EntityDto<int?>
    {

		public string HeadName { get; set; }
		
		
		public string Description { get; set; }
		public List<CreateOrEditIncidendSubCostDto> IncidendSubCost { get; set; }
		public List<CreateOrEditIncidentOtherCostDto> IncidentOtherCost { get; set; }


	}
}