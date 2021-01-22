using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEProposedControlTypes
{
    public class CreateOrEditTblHSEProposedControlTypeViewModel
    {
       public CreateOrEditTblHSEProposedControlTypeDto TblHSEProposedControlType { get; set; }

	   
       
	   public bool IsEditMode => TblHSEProposedControlType.Id.HasValue;
    }
}