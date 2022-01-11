using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InjuryClassifications
{
    public class CreateOrEditInjuryClassificationModalViewModel
    {
       public CreateOrEditInjuryClassificationDto InjuryClassification { get; set; }

	   
       
	   public bool IsEditMode => InjuryClassification.Id.HasValue;
    }
}