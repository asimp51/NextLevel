using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEHazardConditions
{
    public class CreateOrEditTblHSEHazardConditionViewModel
    {
       public CreateOrEditTblHSEHazardConditionDto TblHSEHazardCondition { get; set; }

	   
       
	   public bool IsEditMode => TblHSEHazardCondition.Id.HasValue;
    }
}