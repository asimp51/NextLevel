using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEWorkPermitTypes
{
    public class CreateOrEditTblHSEWorkPermitTypeViewModel
    {
       public CreateOrEditTblHSEWorkPermitTypeDto TblHSEWorkPermitType { get; set; }

	   
       
	   public bool IsEditMode => TblHSEWorkPermitType.Id.HasValue;
    }
}