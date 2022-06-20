using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Analytics.Dtos
{
    public class GetAnalyticReportForEditOutput
    {
		public CreateOrEditAnalyticReportDto AnalyticReport { get; set; }

		public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}
        public ListResultDto<AnayticsCategoryDto> AnayticsCategory { get; set; }
        public ListResultDto<AnayticsCategoryDto> SelectedAnayticsCategory { get; set; }

        
    }
}