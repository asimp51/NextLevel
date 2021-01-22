using GRC.QMS.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSBreakdownCategories
{
    public class CreateOrEditTblQMSBreakdownCategoryViewModel
    {
       public CreateOrEditTblQMSBreakdownCategoryDto TblQMSBreakdownCategory { get; set; }

	   
       
	   public bool IsEditMode => TblQMSBreakdownCategory.Id.HasValue;
    }
}