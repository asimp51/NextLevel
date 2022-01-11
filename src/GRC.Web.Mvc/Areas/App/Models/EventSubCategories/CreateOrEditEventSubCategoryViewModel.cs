using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.EventSubCategories
{
    public class CreateOrEditEventSubCategoryModalViewModel
    {
       public CreateOrEditEventSubCategoryDto EventSubCategory { get; set; }

	   
       
	   public bool IsEditMode => EventSubCategory.Id.HasValue;
    }
}