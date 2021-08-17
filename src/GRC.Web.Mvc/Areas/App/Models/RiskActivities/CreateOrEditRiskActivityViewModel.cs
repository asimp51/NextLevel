using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskActivities
{
    public class CreateOrEditRiskActivityViewModel
    {
       public CreateOrEditRiskActivityDto RiskActivity { get; set; }

	   		public string RiskTitle { get; set;}


       public List<RiskActivityRiskLookupTableDto> RiskActivityRiskList { get; set;}


	   public bool IsEditMode => RiskActivity.Id.HasValue;
    }
}