using GRC.MOC.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.MOCSubCategories
{
    public class CreateOrEditMOCSubCategoryModalViewModel
    {
        public CreateOrEditMOCSubCategoryDto MOCSubCategory { get; set; }

        public string MOCCategoryTitle { get; set; }

        public List<MOCSubCategoryMOCCategoryLookupTableDto> MOCSubCategoryMOCCategoryList { get; set; }

        public bool IsEditMode => MOCSubCategory.Id.HasValue;
    }
}