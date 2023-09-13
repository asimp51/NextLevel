using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskAppetites
{
    public class CreateOrEditRiskAppetiteModalViewModel
    {
        public CreateOrEditRiskAppetiteDto RiskAppetite { get; set; }

        public string RiskTypeTitle { get; set; }

        public List<RiskAppetiteRiskTypeLookupTableDto> RiskAppetiteRiskTypeList { get; set; }

        public bool IsEditMode => RiskAppetite.Id.HasValue;
    }
}