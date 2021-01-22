using GRC.QMS.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSProductCategories
{
    public class CreateOrEditTblQMSProductCategoryViewModel
    {
       public CreateOrEditTblQMSProductCategoryDto TblQMSProductCategory { get; set; }

	   
       
	   public bool IsEditMode => TblQMSProductCategory.Id.HasValue;
    }
}