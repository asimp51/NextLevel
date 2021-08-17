using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Likelihoods
{
    public class CreateOrEditLikelihoodViewModel
    {
       public CreateOrEditLikelihoodDto Likelihood { get; set; }

	   
       
	   public bool IsEditMode => Likelihood.Id.HasValue;
    }
}