using GRC.MOC.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.MOCCategories
{
    public class CreateOrEditMOCCategoryModalViewModel
    {
        public CreateOrEditMOCCategoryDto MOCCategory { get; set; }

        public bool IsEditMode => MOCCategory.Id.HasValue;
    }
}