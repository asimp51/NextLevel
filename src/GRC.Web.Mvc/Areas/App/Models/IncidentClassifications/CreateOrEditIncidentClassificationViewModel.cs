using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentClassifications
{
    public class CreateOrEditIncidentClassificationModalViewModel
    {
       public CreateOrEditIncidentClassificationDto IncidentClassification { get; set; }

	   
       
	   public bool IsEditMode => IncidentClassification.Id.HasValue;
    }
}