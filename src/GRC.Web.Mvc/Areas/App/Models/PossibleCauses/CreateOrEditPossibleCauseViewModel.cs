using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.PossibleCauses
{
    public class CreateOrEditPossibleCauseModalViewModel
    {
       public CreateOrEditPossibleCauseDto PossibleCause { get; set; }

	   
       
	   public bool IsEditMode => PossibleCause.Id.HasValue;
    }
}