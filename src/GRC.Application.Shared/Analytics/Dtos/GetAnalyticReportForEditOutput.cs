using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.Analytics.Dtos
{
    public class GetAnalyticReportForEditOutput
    {
		public CreateOrEditAnalyticReportDto AnalyticReport { get; set; }

        public ListResultDto<AnayticsCategoryDto> AnayticsCategory { get; set; }


    }
}