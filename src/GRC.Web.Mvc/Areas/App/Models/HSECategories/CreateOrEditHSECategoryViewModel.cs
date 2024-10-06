using GRC.HSE.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.HSECategories
{
    public class CreateOrEditHSECategoryModalViewModel
    {
       public CreateOrEditHSECategoryDto HSECategory { get; set; }

		public List<SelectListItem> Frequency { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Daily" },
		new SelectListItem { Value = "2", Text = "Weekly" },
		new SelectListItem { Value = "3", Text = "Fortnightly" },
		new SelectListItem { Value = "4", Text = "Monthly" },
		new SelectListItem { Value = "5", Text = "Quarterly" },
		new SelectListItem { Value = "6", Text = "Yearly" },


	};
		public List<SelectListItem> Impact { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Positive" },
		new SelectListItem { Value = "2", Text = "Negative" },
				new SelectListItem { Value = "3", Text = "No Impact" },


	};

		public bool IsEditMode => HSECategory.Id.HasValue;
    }
}