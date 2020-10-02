using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentCategories
{
    public class CreateOrEditDocumentCategoryViewModel
    {
       public CreateOrEditDocumentCategoryDto DocumentCategory { get; set; }

	   
       
	   public bool IsEditMode => DocumentCategory.Id.HasValue;
    }
}