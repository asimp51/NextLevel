using GRC.RiskManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskHazards
{
    public class CreateOrEditRiskHazardViewModel
    {
       public CreateOrEditRiskHazardDto RiskHazard { get; set; }

	   		public string RiskImpactTitle { get; set;}

		public string RiskTypeTitle { get; set;}


       public List<RiskHazardRiskImpactLookupTableDto> RiskHazardRiskImpactList { get; set;}

public List<RiskHazardRiskTypeLookupTableDto> RiskHazardRiskTypeList { get; set;}


	   public bool IsEditMode => RiskHazard.Id.HasValue;
    }
}