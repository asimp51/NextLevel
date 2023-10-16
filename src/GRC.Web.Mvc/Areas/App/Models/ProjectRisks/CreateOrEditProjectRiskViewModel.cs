using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectRisks
{
    public class CreateOrEditProjectRiskModalViewModel
    {
        public CreateOrEditProjectRiskDto ProjectRisk { get; set; }

        public string ProjectSubTypeTitle { get; set; }

        public List<ProjectRiskProjectSubTypeLookupTableDto> ProjectRiskProjectSubTypeList { get; set; }

        public bool IsEditMode => ProjectRisk.Id.HasValue;
    }
}