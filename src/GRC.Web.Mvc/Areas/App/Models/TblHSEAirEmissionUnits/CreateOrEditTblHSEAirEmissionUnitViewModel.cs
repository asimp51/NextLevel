using GRC.HSE.Master.WasteManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEAirEmissionUnits
{
    public class CreateOrEditTblHSEAirEmissionUnitViewModel
    {
       public CreateOrEditTblHSEAirEmissionUnitDto TblHSEAirEmissionUnit { get; set; }

	   
       
	   public bool IsEditMode => TblHSEAirEmissionUnit.Id.HasValue;
    }
}