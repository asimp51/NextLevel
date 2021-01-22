using GRC.FSMS.Master.PRP.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblFSPRPCategories
{
    public class CreateOrEditTblFSPRPCategoryViewModel
    {
       public CreateOrEditTblFSPRPCategoryDto TblFSPRPCategory { get; set; }

	   
       
	   public bool IsEditMode => TblFSPRPCategory.Id.HasValue;
    }
}