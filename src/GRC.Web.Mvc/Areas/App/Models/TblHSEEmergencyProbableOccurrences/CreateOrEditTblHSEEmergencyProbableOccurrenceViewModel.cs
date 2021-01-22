using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmergencyProbableOccurrences
{
    public class CreateOrEditTblHSEEmergencyProbableOccurrenceViewModel
    {
       public CreateOrEditTblHSEEmergencyProbableOccurrenceDto TblHSEEmergencyProbableOccurrence { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEmergencyProbableOccurrence.Id.HasValue;
    }
}