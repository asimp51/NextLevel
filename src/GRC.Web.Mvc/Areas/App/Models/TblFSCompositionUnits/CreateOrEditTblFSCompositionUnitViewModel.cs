using GRC.FSMS.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblFSCompositionUnits
{
    public class CreateOrEditTblFSCompositionUnitViewModel
    {
       public CreateOrEditTblFSCompositionUnitDto TblFSCompositionUnit { get; set; }

	   
       
	   public bool IsEditMode => TblFSCompositionUnit.Id.HasValue;
    }
}