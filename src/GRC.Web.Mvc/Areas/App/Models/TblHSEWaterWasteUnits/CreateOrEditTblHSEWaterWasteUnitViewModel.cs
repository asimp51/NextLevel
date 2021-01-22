using GRC.HSE.Master.WasteManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEWaterWasteUnits
{
    public class CreateOrEditTblHSEWaterWasteUnitViewModel
    {
       public CreateOrEditTblHSEWaterWasteUnitDto TblHSEWaterWasteUnit { get; set; }

	   
       
	   public bool IsEditMode => TblHSEWaterWasteUnit.Id.HasValue;
    }
}