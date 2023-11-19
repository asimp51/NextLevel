using GRC.Common.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.KPIRisks
{
    public class CreateOrEditKPIRiskViewModel
    {
        public CreateOrEditKPIRiskDto KPIRisk { get; set; }

        public string KPIKPIName { get; set; }

        public string RiskTitle { get; set; }

        public List<KPIRiskKPILookupTableDto> KPIRiskKPIList { get; set; }

        public List<KPIRiskRiskLookupTableDto> KPIRiskRiskList { get; set; }

        public bool IsEditMode => KPIRisk.Id.HasValue;
    }
}