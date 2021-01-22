using GRC.HSE.Master.WasteManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSESolidWasteUnits
{
    public class CreateOrEditTblHSESolidWasteUnitViewModel
    {
       public CreateOrEditTblHSESolidWasteUnitDto TblHSESolidWasteUnit { get; set; }

	   
       
	   public bool IsEditMode => TblHSESolidWasteUnit.Id.HasValue;
    }
}