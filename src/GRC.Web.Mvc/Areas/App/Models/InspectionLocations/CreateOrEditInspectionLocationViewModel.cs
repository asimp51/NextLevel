using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InspectionLocations
{
    public class CreateOrEditInspectionLocationModalViewModel
    {
        public CreateOrEditInspectionLocationDto InspectionLocation { get; set; }

        public bool IsEditMode => InspectionLocation.Id.HasValue;
    }
}