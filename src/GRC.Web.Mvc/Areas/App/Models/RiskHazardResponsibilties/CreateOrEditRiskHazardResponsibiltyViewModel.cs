using GRC.RiskManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskHazardResponsibilties
{
    public class CreateOrEditRiskHazardResponsibiltyViewModel
    {
       public CreateOrEditRiskHazardResponsibiltyDto RiskHazardResponsibilty { get; set; }

	   		public string RiskHazardDescription { get; set;}

		public string UserName { get; set;}


       public List<RiskHazardResponsibiltyRiskHazardLookupTableDto> RiskHazardResponsibiltyRiskHazardList { get; set;}

public List<RiskHazardResponsibiltyUserLookupTableDto> RiskHazardResponsibiltyUserList { get; set;}


	   public bool IsEditMode => RiskHazardResponsibilty.Id.HasValue;
    }
}