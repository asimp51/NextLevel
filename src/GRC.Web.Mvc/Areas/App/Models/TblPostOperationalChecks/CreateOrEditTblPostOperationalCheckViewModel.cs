using GRC.FSMS.Master.PRP.Monitoring.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblPostOperationalChecks
{
    public class CreateOrEditTblPostOperationalCheckViewModel
    {
       public CreateOrEditTblPostOperationalCheckDto TblPostOperationalCheck { get; set; }

	   
       
	   public bool IsEditMode => TblPostOperationalCheck.Id.HasValue;
    }
}