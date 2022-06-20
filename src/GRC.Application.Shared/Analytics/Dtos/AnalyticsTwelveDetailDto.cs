
using System;
using Abp.Application.Services.Dto;

namespace GRC.Analytics.Dtos
{
    public class AnalyticsTwelveDetailDto : EntityDto
    {
		public decimal? Count { get; set; }

		public string Value { get; set; }


		 public int? AnalyticsTwelveId { get; set; }

		 		 public int? AnayticsCategoryId { get; set; }

		 
    }
}