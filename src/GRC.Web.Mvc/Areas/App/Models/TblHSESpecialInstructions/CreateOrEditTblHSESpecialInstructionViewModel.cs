using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSESpecialInstructions
{
    public class CreateOrEditTblHSESpecialInstructionViewModel
    {
       public CreateOrEditTblHSESpecialInstructionDto TblHSESpecialInstruction { get; set; }

	   
       
	   public bool IsEditMode => TblHSESpecialInstruction.Id.HasValue;
    }
}