using GRC.QMS.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSIncomingMaterialCategories
{
    public class CreateOrEditTblQMSIncomingMaterialCategoryViewModel
    {
       public CreateOrEditTblQMSIncomingMaterialCategoryDto TblQMSIncomingMaterialCategory { get; set; }

	   
       
	   public bool IsEditMode => TblQMSIncomingMaterialCategory.Id.HasValue;
    }
}