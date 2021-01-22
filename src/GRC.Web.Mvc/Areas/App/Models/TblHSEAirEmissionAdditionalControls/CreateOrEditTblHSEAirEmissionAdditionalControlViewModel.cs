using GRC.HSE.Master.WasteManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEAirEmissionAdditionalControls
{
    public class CreateOrEditTblHSEAirEmissionAdditionalControlViewModel
    {
       public CreateOrEditTblHSEAirEmissionAdditionalControlDto TblHSEAirEmissionAdditionalControl { get; set; }

	   
       
	   public bool IsEditMode => TblHSEAirEmissionAdditionalControl.Id.HasValue;
    }
}