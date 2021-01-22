using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEIncidentCategories
{
    public class CreateOrEditTblHSEIncidentCategoryViewModel
    {
       public CreateOrEditTblHSEIncidentCategoryDto TblHSEIncidentCategory { get; set; }

	   
       
	   public bool IsEditMode => TblHSEIncidentCategory.Id.HasValue;
    }
}