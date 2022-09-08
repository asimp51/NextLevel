using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskControls
{
    public class CreateOrEditRiskControlViewModel
    {
       public CreateOrEditRiskControlDto RiskControl { get; set; }

	   		public string RiskHazardDescription { get; set;}


       public List<RiskControlRiskHazardLookupTableDto> RiskControlRiskHazardList { get; set;}


	   public bool IsEditMode => RiskControl.Id.HasValue;
    }
}