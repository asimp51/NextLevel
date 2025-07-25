using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ERMAssessments
{
    public class CreateOrEditERMAssessmentViewModel
    {
        public CreateOrEditERMAssessmentDto ERMAssessment { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public List<ERMAssessmentOrganizationUnitLookupTableDto> ERMAssessmentOrganizationUnitList { get; set; }

        public bool IsEditMode => ERMAssessment.Id.HasValue;
    }
}