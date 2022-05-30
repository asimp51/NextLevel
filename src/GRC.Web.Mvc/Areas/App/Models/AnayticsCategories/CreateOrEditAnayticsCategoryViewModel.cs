using GRC.Analytics.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AnayticsCategories
{
    public class CreateOrEditAnayticsCategoryViewModel
    {
       public CreateOrEditAnayticsCategoryDto AnayticsCategory { get; set; }

	   
       
	   public bool IsEditMode => AnayticsCategory.Id.HasValue;
    }
}