
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentEstimatorDto : EntityDto<int?>
    {

		public string Description { get; set; }
		
		

    }
}