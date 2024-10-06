using GRC.Inspection.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.EventSubCategories
{
    public class CreateOrEditEventSubCategoryModalViewModel
    {
       public CreateOrEditEventSubCategoryDto EventSubCategory { get; set; }

		public List<SelectListItem> Event { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Accident (unpleasant incident with human injury or loss of some kind)" },
		new SelectListItem { Value = "2", Text = "Near Miss (unpleasant incident with no human injury or loss" },
		new SelectListItem { Value = "3", Text = "Observation / Dangerous situation" },



	};

		public bool IsEditMode => EventSubCategory.Id.HasValue;
    }
}