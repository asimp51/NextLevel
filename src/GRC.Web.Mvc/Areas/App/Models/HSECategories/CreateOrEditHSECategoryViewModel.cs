using GRC.HSE.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.HSECategories
{
    public class CreateOrEditHSECategoryModalViewModel
    {
       public CreateOrEditHSECategoryDto HSECategory { get; set; }

	   
       
	   public bool IsEditMode => HSECategory.Id.HasValue;
    }
}