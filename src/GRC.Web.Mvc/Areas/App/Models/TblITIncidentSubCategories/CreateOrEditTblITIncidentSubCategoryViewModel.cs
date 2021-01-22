using GRC.ISMS.Master.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblITIncidentSubCategories
{
    public class CreateOrEditTblITIncidentSubCategoryViewModel
    {
       public CreateOrEditTblITIncidentSubCategoryDto TblITIncidentSubCategory { get; set; }

	   		public string TblITIncidentCategoryIncidentCategory { get; set;}


       public List<TblITIncidentSubCategoryTblITIncidentCategoryLookupTableDto> TblITIncidentSubCategoryTblITIncidentCategoryList { get; set;}


	   public bool IsEditMode => TblITIncidentSubCategory.Id.HasValue;
    }
}