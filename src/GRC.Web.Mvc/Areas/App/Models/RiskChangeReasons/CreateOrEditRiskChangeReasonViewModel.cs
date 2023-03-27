using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskChangeReasons
{
    public class CreateOrEditRiskChangeReasonModalViewModel
    {
       public CreateOrEditRiskChangeReasonDto RiskChangeReason { get; set; }

	   
       
	   public bool IsEditMode => RiskChangeReason.Id.HasValue;
    }
}