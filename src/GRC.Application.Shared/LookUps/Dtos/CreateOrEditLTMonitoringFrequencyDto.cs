
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLTMonitoringFrequencyDto : EntityDto<int?>
    {

		public string FrequencyName { get; set; }
		
		

    }
}