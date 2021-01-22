using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblFSItems
{
    public class CreateOrEditTblFSItemViewModel
    {
       public CreateOrEditTblFSItemDto TblFSItem { get; set; }

	   
       
	   public bool IsEditMode => TblFSItem.Id.HasValue;
    }
}