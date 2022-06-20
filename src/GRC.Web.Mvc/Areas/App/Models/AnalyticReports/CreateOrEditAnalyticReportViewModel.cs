using GRC.Analytics.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;
using Abp.Application.Services.Dto;

namespace GRC.Web.Areas.App.Models.AnalyticReports
{
    public class CreateOrEditAnalyticReportModalViewModel
    {
       public CreateOrEditAnalyticReportDto AnalyticReport { get; set; }

	   		public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}


       public List<AnalyticReportUserLookupTableDto> AnalyticReportUserList { get; set;}

public List<AnalyticReportOrganizationUnitLookupTableDto> AnalyticReportOrganizationUnitList { get; set;}

        public ListResultDto<AnayticsCategoryDto> AnayticsCategory { get; set; }
        public ListResultDto<AnayticsCategoryDto> SelectedAnayticsCategory { get; set; }

        public bool IsEditMode => AnalyticReport.Id.HasValue;
    }
}