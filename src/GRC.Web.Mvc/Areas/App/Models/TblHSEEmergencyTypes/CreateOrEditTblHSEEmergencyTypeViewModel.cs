using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmergencyTypes
{
    public class CreateOrEditTblHSEEmergencyTypeViewModel
    {
       public CreateOrEditTblHSEEmergencyTypeDto TblHSEEmergencyType { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEmergencyType.Id.HasValue;
    }
}