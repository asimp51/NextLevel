using GRC.RiskManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.HazardResponsibilities
{
    public class CreateOrEditHazardResponsibilityViewModel
    {
       public CreateOrEditHazardResponsibilityDto HazardResponsibility { get; set; }

	   		public string RiskHazardDescription { get; set;}

		public string UserName { get; set;}


       public List<HazardResponsibilityRiskHazardLookupTableDto> HazardResponsibilityRiskHazardList { get; set;}

public List<HazardResponsibilityUserLookupTableDto> HazardResponsibilityUserList { get; set;}


	   public bool IsEditMode => HazardResponsibility.Id.HasValue;
    }
}