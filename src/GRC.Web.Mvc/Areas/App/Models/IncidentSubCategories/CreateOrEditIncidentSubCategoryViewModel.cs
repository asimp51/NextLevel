using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentSubCategories
{
    public class CreateOrEditIncidentSubCategoryModalViewModel
    {
       public CreateOrEditIncidentSubCategoryDto IncidentSubCategory { get; set; }

	   		public string IncidentCategoryCategoryName { get; set;}


       public List<IncidentSubCategoryIncidentCategoryLookupTableDto> IncidentSubCategoryIncidentCategoryList { get; set;}


	   public bool IsEditMode => IncidentSubCategory.Id.HasValue;
    }
}