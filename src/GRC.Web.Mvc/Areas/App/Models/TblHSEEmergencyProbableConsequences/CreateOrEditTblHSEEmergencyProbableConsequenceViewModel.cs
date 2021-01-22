using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmergencyProbableConsequences
{
    public class CreateOrEditTblHSEEmergencyProbableConsequenceViewModel
    {
       public CreateOrEditTblHSEEmergencyProbableConsequenceDto TblHSEEmergencyProbableConsequence { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEmergencyProbableConsequence.Id.HasValue;
    }
}