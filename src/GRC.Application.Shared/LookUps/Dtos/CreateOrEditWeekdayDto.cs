
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditWeekdayDto : EntityDto<int?>
    {

		public string DayName { get; set; }
		
		
		 public int? ProjectId { get; set; }
		 
		 
    }
}