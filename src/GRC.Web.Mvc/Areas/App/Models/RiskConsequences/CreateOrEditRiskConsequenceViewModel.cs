using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskConsequences
{
    public class CreateOrEditRiskConsequenceModalViewModel
    {
        public CreateOrEditRiskConsequenceDto RiskConsequence { get; set; }

        public string RiskHazardDescription { get; set; }

        public List<RiskConsequenceRiskHazardLookupTableDto> RiskConsequenceRiskHazardList { get; set; }

        public bool IsEditMode => RiskConsequence.Id.HasValue;
    }
}