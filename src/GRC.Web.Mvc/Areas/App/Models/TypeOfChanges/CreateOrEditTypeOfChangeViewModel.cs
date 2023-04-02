using GRC.MOC.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TypeOfChanges
{
    public class CreateOrEditTypeOfChangeModalViewModel
    {
        public CreateOrEditTypeOfChangeDto TypeOfChange { get; set; }

        public bool IsEditMode => TypeOfChange.Id.HasValue;
    }
}