using GRC.Analytics.Dtos;

using Abp.Extensions;
using Abp.Application.Services.Dto;

namespace GRC.Web.Areas.App.Models.AnalyticReports
{
    public class CreateOrEditAnalyticReportModalViewModel
    {
       public CreateOrEditAnalyticReportDto AnalyticReport { get; set; }

        public ListResultDto<AnayticsCategoryDto> AnayticsCategory { get; set; }


        public bool IsEditMode => AnalyticReport.Id.HasValue;
    }
}