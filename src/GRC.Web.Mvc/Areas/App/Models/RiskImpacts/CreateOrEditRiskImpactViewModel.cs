using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskImpacts
{
    public class CreateOrEditRiskImpactModalViewModel
    {
       public CreateOrEditRiskImpactDto RiskImpact { get; set; }

	   
       
	   public bool IsEditMode => RiskImpact.Id.HasValue;
    }
}