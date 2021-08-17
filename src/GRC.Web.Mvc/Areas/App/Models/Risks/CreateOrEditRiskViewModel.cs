using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Risks
{
    public class CreateOrEditRiskViewModel
    {
       public CreateOrEditRiskDto Risk { get; set; }

	   		public string OrganizationUnitDisplayName { get; set;}


       public List<RiskOrganizationUnitLookupTableDto> RiskOrganizationUnitList { get; set;}


	   public bool IsEditMode => Risk.Id.HasValue;
    }
}