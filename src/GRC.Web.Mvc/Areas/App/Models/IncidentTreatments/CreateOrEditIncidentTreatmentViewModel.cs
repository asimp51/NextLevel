using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentTreatments
{
    public class CreateOrEditIncidentTreatmentModalViewModel
    {
       public CreateOrEditIncidentTreatmentDto IncidentTreatment { get; set; }

	   
       
	   public bool IsEditMode => IncidentTreatment.Id.HasValue;
    }
}