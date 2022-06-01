using GRC.Analytics.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AnalyticsTwelveDetails
{
    public class CreateOrEditAnalyticsTwelveDetailViewModel
    {
       public CreateOrEditAnalyticsTwelveDetailDto AnalyticsTwelveDetail { get; set; }

	   		public string AnalyticsTwelveTitle { get; set;}

		public string AnayticsCategoryDisplayName { get; set;}


       public List<AnalyticsTwelveDetailAnalyticsTwelveLookupTableDto> AnalyticsTwelveDetailAnalyticsTwelveList { get; set;}

public List<AnalyticsTwelveDetailAnayticsCategoryLookupTableDto> AnalyticsTwelveDetailAnayticsCategoryList { get; set;}


	   public bool IsEditMode => AnalyticsTwelveDetail.Id.HasValue;
    }
}