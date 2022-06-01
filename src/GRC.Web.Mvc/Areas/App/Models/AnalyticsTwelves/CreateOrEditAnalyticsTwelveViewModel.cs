using GRC.Analytics.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AnalyticsTwelves
{
    public class CreateOrEditAnalyticsTwelveViewModel
    {
       public CreateOrEditAnalyticsTwelveDto AnalyticsTwelve { get; set; }

	   		public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string HSESiteSiteName { get; set;}

		public string AnalyticReportReportName { get; set;}


       public List<AnalyticsTwelveUserLookupTableDto> AnalyticsTwelveUserList { get; set;}

public List<AnalyticsTwelveOrganizationUnitLookupTableDto> AnalyticsTwelveOrganizationUnitList { get; set;}

public List<AnalyticsTwelveHSESiteLookupTableDto> AnalyticsTwelveHSESiteList { get; set;}

public List<AnalyticsTwelveAnalyticReportLookupTableDto> AnalyticsTwelveAnalyticReportList { get; set;}


	   public bool IsEditMode => AnalyticsTwelve.Id.HasValue;
    }
}