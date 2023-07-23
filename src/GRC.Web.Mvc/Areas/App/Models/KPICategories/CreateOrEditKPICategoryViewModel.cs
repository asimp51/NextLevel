using GRC.KPIManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.KPICategories
{
    public class CreateOrEditKPICategoryModalViewModel
    {
        public CreateOrEditKPICategoryDto KPICategory { get; set; }

        public bool IsEditMode => KPICategory.Id.HasValue;
    }
}