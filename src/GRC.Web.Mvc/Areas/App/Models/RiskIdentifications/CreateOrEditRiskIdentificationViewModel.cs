using GRC.MOC.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskIdentifications
{
    public class CreateOrEditRiskIdentificationModalViewModel
    {
        public CreateOrEditRiskIdentificationDto RiskIdentification { get; set; }

        public string RiskCategoryTitle { get; set; }

        public string ManagementOfChangeDescription { get; set; }

        public List<RiskIdentificationRiskCategoryLookupTableDto> RiskIdentificationRiskCategoryList { get; set; }

        public List<RiskIdentificationManagementOfChangeLookupTableDto> RiskIdentificationManagementOfChangeList { get; set; }

        public bool IsEditMode => RiskIdentification.Id.HasValue;
    }
}