using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SuggestedChanges
{
    public class CreateOrEditSuggestedChangeModalViewModel
    {
       public CreateOrEditSuggestedChangeDto SuggestedChange { get; set; }

	   
       
	   public bool IsEditMode => SuggestedChange.Id.HasValue;
    }
}