using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskCauses
{
    public class CreateOrEditRiskCauseModalViewModel
    {
        public CreateOrEditRiskCauseDto RiskCause { get; set; }

        public string RiskHazardDescription { get; set; }

        public List<RiskCauseRiskHazardLookupTableDto> RiskCauseRiskHazardList { get; set; }

        public bool IsEditMode => RiskCause.Id.HasValue;
    }
}