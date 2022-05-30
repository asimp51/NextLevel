using GRC.Analytics.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AnalyticReportDetails
{
    public class CreateOrEditAnalyticReportDetailModalViewModel
    {
       public CreateOrEditAnalyticReportDetailDto AnalyticReportDetail { get; set; }

	   		public string AnalyticReportReportName { get; set;}

		public string AnayticsCategoryDisplayName { get; set;}


       public List<AnalyticReportDetailAnalyticReportLookupTableDto> AnalyticReportDetailAnalyticReportList { get; set;}


	   public bool IsEditMode => AnalyticReportDetail.Id.HasValue;
    }
}