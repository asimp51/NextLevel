
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Analytics.Dtos
{
    public class CreateOrEditAnalyticsTwelveDetailDto : EntityDto<int?>
    {

		public decimal? Count { get; set; }
		
		
		public string Value { get; set; }
		
		
		 public int? AnalyticsTwelveId { get; set; }
		 
		 		 public int? AnayticsCategoryId { get; set; }
		 
		 
    }
}