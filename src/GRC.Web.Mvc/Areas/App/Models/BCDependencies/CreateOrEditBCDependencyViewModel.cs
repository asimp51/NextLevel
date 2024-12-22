using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCDependencies
{
    public class CreateOrEditBCDependencyModalViewModel
    {
        public CreateOrEditBCDependencyDto BCDependency { get; set; }

        public bool IsEditMode => BCDependency.Id.HasValue;
    }
}