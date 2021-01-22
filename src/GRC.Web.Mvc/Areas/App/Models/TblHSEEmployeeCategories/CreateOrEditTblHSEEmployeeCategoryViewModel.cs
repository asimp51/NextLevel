using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmployeeCategories
{
    public class CreateOrEditTblHSEEmployeeCategoryViewModel
    {
       public CreateOrEditTblHSEEmployeeCategoryDto TblHSEEmployeeCategory { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEmployeeCategory.Id.HasValue;
    }
}