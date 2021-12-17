using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentCategories
{
    public class CreateOrEditIncidentCategoryModalViewModel
    {
       public CreateOrEditIncidentCategoryDto IncidentCategory { get; set; }

	   
       
	   public bool IsEditMode => IncidentCategory.Id.HasValue;
    }
}