
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Analytics.Dtos
{
    public class CreateOrEditAnalyticReportDetailDto : EntityDto<int?>
    {

		 public int? AnalyticReportId { get; set; }
		 
		 		 public int? AnayticsCategoryId { get; set; }
		 
		 
    }
}