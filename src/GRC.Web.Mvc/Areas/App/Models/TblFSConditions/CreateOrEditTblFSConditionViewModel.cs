using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblFSConditions
{
    public class CreateOrEditTblFSConditionViewModel
    {
       public CreateOrEditTblFSConditionDto TblFSCondition { get; set; }

	   
       
	   public bool IsEditMode => TblFSCondition.Id.HasValue;
    }
}