using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEHazardCategories
{
    public class CreateOrEditTblHSEHazardCategoryViewModel
    {
       public CreateOrEditTblHSEHazardCategoryDto TblHSEHazardCategory { get; set; }

	   
       
	   public bool IsEditMode => TblHSEHazardCategory.Id.HasValue;
    }
}