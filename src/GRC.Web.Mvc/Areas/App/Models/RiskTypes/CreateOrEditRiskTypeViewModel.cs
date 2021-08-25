using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskTypes
{
    public class CreateOrEditRiskTypeModalViewModel
    {
       public CreateOrEditRiskTypeDto RiskType { get; set; }

	   
       
	   public bool IsEditMode => RiskType.Id.HasValue;
    }
}