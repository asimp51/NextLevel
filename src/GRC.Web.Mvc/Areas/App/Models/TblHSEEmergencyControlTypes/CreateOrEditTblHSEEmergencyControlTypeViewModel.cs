using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmergencyControlTypes
{
    public class CreateOrEditTblHSEEmergencyControlTypeViewModel
    {
       public CreateOrEditTblHSEEmergencyControlTypeDto TblHSEEmergencyControlType { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEmergencyControlType.Id.HasValue;
    }
}