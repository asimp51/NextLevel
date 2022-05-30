using GRC.Analytics.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AnalyticsTwelves
{
    public class CreateOrEditAnalyticsTwelveViewModel
    {
       public CreateOrEditAnalyticsTwelveDto AnalyticsTwelve { get; set; }

	   		public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string HSESiteSiteName { get; set;}


       
	   public bool IsEditMode => AnalyticsTwelve.Id.HasValue;
    }
}