using GRC.FSMS.Master.PRP.Monitoring.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblPreOperationalChecks
{
    public class CreateOrEditTblPreOperationalCheckViewModel
    {
       public CreateOrEditTblPreOperationalCheckDto TblPreOperationalCheck { get; set; }

	   
       
	   public bool IsEditMode => TblPreOperationalCheck.Id.HasValue;
    }
}