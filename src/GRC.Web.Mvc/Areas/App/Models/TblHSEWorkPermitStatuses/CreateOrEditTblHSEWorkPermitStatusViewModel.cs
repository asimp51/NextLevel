using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEWorkPermitStatuses
{
    public class CreateOrEditTblHSEWorkPermitStatusViewModel
    {
       public CreateOrEditTblHSEWorkPermitStatusDto TblHSEWorkPermitStatus { get; set; }

	   
       
	   public bool IsEditMode => TblHSEWorkPermitStatus.Id.HasValue;
    }
}