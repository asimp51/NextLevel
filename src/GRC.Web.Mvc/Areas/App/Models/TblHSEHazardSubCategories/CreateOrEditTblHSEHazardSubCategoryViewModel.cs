using GRC.HSE.Master.Planning.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEHazardSubCategories
{
    public class CreateOrEditTblHSEHazardSubCategoryViewModel
    {
       public CreateOrEditTblHSEHazardSubCategoryDto TblHSEHazardSubCategory { get; set; }

	   		public string TblHSEHazardCategoryHazardCategoryName { get; set;}


       public List<TblHSEHazardSubCategoryTblHSEHazardCategoryLookupTableDto> TblHSEHazardSubCategoryTblHSEHazardCategoryList { get; set;}


	   public bool IsEditMode => TblHSEHazardSubCategory.Id.HasValue;
    }
}