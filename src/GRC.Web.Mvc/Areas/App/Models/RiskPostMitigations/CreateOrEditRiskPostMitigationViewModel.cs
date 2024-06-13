using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskPostMitigations
{
    public class CreateOrEditRiskPostMitigationModalViewModel
    {
        public CreateOrEditRiskPostMitigationDto RiskPostMitigation { get; set; }

        public string RiskHazardDescription { get; set; }

        public List<RiskPostMitigationRiskHazardLookupTableDto> RiskPostMitigationRiskHazardList { get; set; }

        public bool IsEditMode => RiskPostMitigation.Id.HasValue;
    }
}