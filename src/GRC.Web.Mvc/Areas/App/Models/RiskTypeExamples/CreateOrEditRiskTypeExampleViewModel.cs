using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskTypeExamples
{
    public class CreateOrEditRiskTypeExampleModalViewModel
    {
        public CreateOrEditRiskTypeExampleDto RiskTypeExample { get; set; }

        public string RiskTypeTitle { get; set; }

        public List<RiskTypeExampleRiskTypeLookupTableDto> RiskTypeExampleRiskTypeList { get; set; }

        public bool IsEditMode => RiskTypeExample.Id.HasValue;
    }
}