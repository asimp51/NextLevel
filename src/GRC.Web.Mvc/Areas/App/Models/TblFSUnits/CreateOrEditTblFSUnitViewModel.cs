using GRC.FSMS.Master.Recal.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblFSUnits
{
    public class CreateOrEditTblFSUnitViewModel
    {
       public CreateOrEditTblFSUnitDto TblFSUnit { get; set; }

	   
       
	   public bool IsEditMode => TblFSUnit.Id.HasValue;
    }
}