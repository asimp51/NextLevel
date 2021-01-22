using GRC.HSE.Master.WasteManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEWaterWasteCompositions
{
    public class CreateOrEditTblHSEWaterWasteCompositionViewModel
    {
       public CreateOrEditTblHSEWaterWasteCompositionDto TblHSEWaterWasteComposition { get; set; }

	   
       
	   public bool IsEditMode => TblHSEWaterWasteComposition.Id.HasValue;
    }
}