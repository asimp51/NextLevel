using GRC.HSE.Master.WasteManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEWaterWasteAdditionalControls
{
    public class CreateOrEditTblHSEWaterWasteAdditionalControlViewModel
    {
       public CreateOrEditTblHSEWaterWasteAdditionalControlDto TblHSEWaterWasteAdditionalControl { get; set; }

	   
       
	   public bool IsEditMode => TblHSEWaterWasteAdditionalControl.Id.HasValue;
    }
}