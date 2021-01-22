using GRC.HSE.Master.WasteManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSESolidWasteTypes
{
    public class CreateOrEditTblHSESolidWasteTypeViewModel
    {
       public CreateOrEditTblHSESolidWasteTypeDto TblHSESolidWasteType { get; set; }

	   
       
	   public bool IsEditMode => TblHSESolidWasteType.Id.HasValue;
    }
}