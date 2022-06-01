using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Analytics.Dtos
{
    public class GetAnalyticsTwelveDetailForEditOutput
    {
		public CreateOrEditAnalyticsTwelveDetailDto AnalyticsTwelveDetail { get; set; }

		public string AnalyticsTwelveTitle { get; set;}

		public string AnayticsCategoryDisplayName { get; set;}


    }
}