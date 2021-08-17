using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskMitigations
{
    public class CreateOrEditRiskMitigationViewModel
    {
       public CreateOrEditRiskMitigationDto RiskMitigation { get; set; }

	   		public string RiskHazardDescription { get; set;}


       public List<RiskMitigationRiskHazardLookupTableDto> RiskMitigationRiskHazardList { get; set;}


	   public bool IsEditMode => RiskMitigation.Id.HasValue;
    }
}