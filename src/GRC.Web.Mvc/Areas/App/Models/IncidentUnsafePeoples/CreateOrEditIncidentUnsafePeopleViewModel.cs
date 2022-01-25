using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentUnsafePeoples
{
    public class CreateOrEditIncidentUnsafePeopleModalViewModel
    {
       public CreateOrEditIncidentUnsafePeopleDto IncidentUnsafePeople { get; set; }

	   
       
	   public bool IsEditMode => IncidentUnsafePeople.Id.HasValue;
    }
}