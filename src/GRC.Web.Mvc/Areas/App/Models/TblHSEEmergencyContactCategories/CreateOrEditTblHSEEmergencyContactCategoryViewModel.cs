using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmergencyContactCategories
{
    public class CreateOrEditTblHSEEmergencyContactCategoryViewModel
    {
       public CreateOrEditTblHSEEmergencyContactCategoryDto TblHSEEmergencyContactCategory { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEmergencyContactCategory.Id.HasValue;
    }
}