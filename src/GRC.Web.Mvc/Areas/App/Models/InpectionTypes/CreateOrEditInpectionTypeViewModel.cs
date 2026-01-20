using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InpectionTypes
{
    public class CreateOrEditInpectionTypeModalViewModel
    {
        public CreateOrEditInpectionTypeDto InpectionType { get; set; }

        public bool IsEditMode => InpectionType.Id.HasValue;
    }
}