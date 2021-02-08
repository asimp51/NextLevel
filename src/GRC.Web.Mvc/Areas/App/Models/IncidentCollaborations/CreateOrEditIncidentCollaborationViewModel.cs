using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentCollaborations
{
    public class CreateOrEditIncidentCollaborationModalViewModel
    {
       public CreateOrEditIncidentCollaborationDto IncidentCollaboration { get; set; }

	   		public string IncidentIncidentName { get; set;}

		public string UserName { get; set;}


       
	   public bool IsEditMode => IncidentCollaboration.Id.HasValue;
    }
}