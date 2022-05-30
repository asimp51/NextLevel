using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentHarms
{
    public class CreateOrEditIncidentHarmViewModel
    {
       public CreateOrEditIncidentHarmDto IncidentHarm { get; set; }

	   		public string IncidentIncidentName { get; set;}


       
	   public bool IsEditMode => IncidentHarm.Id.HasValue;
    }
}