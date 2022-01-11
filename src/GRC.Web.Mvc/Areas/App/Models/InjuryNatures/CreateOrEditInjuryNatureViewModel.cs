using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InjuryNatures
{
    public class CreateOrEditInjuryNatureModalViewModel
    {
       public CreateOrEditInjuryNatureDto InjuryNature { get; set; }

	   
       
	   public bool IsEditMode => InjuryNature.Id.HasValue;
    }
}