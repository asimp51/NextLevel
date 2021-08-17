using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Consequences
{
    public class CreateOrEditConsequenceViewModel
    {
       public CreateOrEditConsequenceDto Consequence { get; set; }

	   
       
	   public bool IsEditMode => Consequence.Id.HasValue;
    }
}