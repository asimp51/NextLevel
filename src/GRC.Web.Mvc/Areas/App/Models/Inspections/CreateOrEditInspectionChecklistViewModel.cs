using GRC.Inspections.Dtos;

namespace GRC.Web.Areas.App.Models.Inspections
{
    public class CreateOrEditInspectionChecklistViewModel
    {
        public CreateOrEditInspectionChecklistDto InspectionChecklist { get; set; }

        public bool IsEditMode => InspectionChecklist?.Id != null;
    }
}
