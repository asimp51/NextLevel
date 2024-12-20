using GRC.Inspection.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models
{
    public class IncidentDataSource
    {
        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

        public IncidentDto Incident { get; set; }

        public string UserName { get; set; }

        public bool IsReviewer { get; set; }
        public string IncidentCategoryCategoryName { get; set; }

        public string IncidentSubCategoryName { get; set; }

        public string UserName2 { get; set; }

        public string UserName3 { get; set; }

        public string IncidentAnalysisName { get; set; }

        public string IncidentTreatmentName { get; set; }

        public string UserName4 { get; set; }
        public int TaskCount { get; set; }


        public string OrganizationUnitDisplayName { get; set; }

        public string IncidentUnsafeConditionName { get; set; }

        public string IncidentUnsafePeopleName { get; set; }

        public string IncidentPreventionName { get; set; }

    }
}
