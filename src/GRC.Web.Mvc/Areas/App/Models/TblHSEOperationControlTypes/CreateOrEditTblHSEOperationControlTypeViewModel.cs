using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEOperationControlTypes
{
    public class CreateOrEditTblHSEOperationControlTypeViewModel
    {
       public CreateOrEditTblHSEOperationControlTypeDto TblHSEOperationControlType { get; set; }

	   
       
	   public bool IsEditMode => TblHSEOperationControlType.Id.HasValue;
    }
}