using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEAspectConditions
{
    public class CreateOrEditTblHSEAspectConditionViewModel
    {
       public CreateOrEditTblHSEAspectConditionDto TblHSEAspectCondition { get; set; }

	   
       
	   public bool IsEditMode => TblHSEAspectCondition.Id.HasValue;
    }
}