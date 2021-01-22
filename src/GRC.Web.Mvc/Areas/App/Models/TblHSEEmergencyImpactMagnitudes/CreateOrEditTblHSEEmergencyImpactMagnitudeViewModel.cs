using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmergencyImpactMagnitudes
{
    public class CreateOrEditTblHSEEmergencyImpactMagnitudeViewModel
    {
       public CreateOrEditTblHSEEmergencyImpactMagnitudeDto TblHSEEmergencyImpactMagnitude { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEmergencyImpactMagnitude.Id.HasValue;
    }
}