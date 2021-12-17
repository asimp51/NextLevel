using GRC.Inpection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentAnalysises
{
    public class CreateOrEditIncidentAnalysisModalViewModel
    {
       public CreateOrEditIncidentAnalysisDto IncidentAnalysis { get; set; }

	   
       
	   public bool IsEditMode => IncidentAnalysis.Id.HasValue;
    }
}