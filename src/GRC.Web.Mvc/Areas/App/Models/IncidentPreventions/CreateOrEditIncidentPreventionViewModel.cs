using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentPreventions
{
    public class CreateOrEditIncidentPreventionModalViewModel
    {
       public CreateOrEditIncidentPreventionDto IncidentPrevention { get; set; }

	   
       
	   public bool IsEditMode => IncidentPrevention.Id.HasValue;
    }
}