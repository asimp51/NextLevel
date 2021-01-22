using GRC.HSE.Master.WasteManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEAirEmissionCompositions
{
    public class CreateOrEditTblHSEAirEmissionCompositionViewModel
    {
       public CreateOrEditTblHSEAirEmissionCompositionDto TblHSEAirEmissionComposition { get; set; }

	   
       
	   public bool IsEditMode => TblHSEAirEmissionComposition.Id.HasValue;
    }
}