using GRC.ISMS.Master.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblITIncidentCategories
{
    public class CreateOrEditTblITIncidentCategoryViewModel
    {
       public CreateOrEditTblITIncidentCategoryDto TblITIncidentCategory { get; set; }

	   
       
	   public bool IsEditMode => TblITIncidentCategory.Id.HasValue;
    }
}