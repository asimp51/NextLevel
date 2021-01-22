using GRC.FSMS.Master.PRP.Monitoring.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblPreRequisitePrograms
{
    public class CreateOrEditTblPreRequisiteProgramViewModel
    {
       public CreateOrEditTblPreRequisiteProgramDto TblPreRequisiteProgram { get; set; }

	   
       
	   public bool IsEditMode => TblPreRequisiteProgram.Id.HasValue;
    }
}