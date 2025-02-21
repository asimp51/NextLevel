using DevExpress.DataAccess.ObjectBinding;
using GRC.InternalAudit.Dtos;
using GRC.InternalAudit;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using GRC.Inspection;
using GRC.Inspection.Dtos;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Incident")]
    [HighlightedClass]
    public class IncidentDataSource
    {
        public IncidentDto Incident { get; set; }
        public List<IncidentInjuryDto> IncidentInjury { get; set; }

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
        public string ClassificationName { get; set; }

        public string IncidentUnsafeConditionName { get; set; }

        public string IncidentUnsafePeopleName { get; set; }

        public string IncidentPreventionName { get; set; }

        public string IncidentPreventionData { get; set; }

        public string IncidentHarmDataName { get; set; }
        public string WeatherConditionName { get; set; }
        public string InjuryDesignation { get; set; }
        public string InjuryDepartment { get; set; }
        public virtual string InjuryNatureDataName { get; set; }

        public virtual string IncidentTreatmentDataName { get; set; }
        public string InjuryClassificationName { get; set; }
        public virtual string BodyPartDataName { get; set; }
        public virtual string UnsafeWorkplaceDataNames { get; set; }
        public virtual string UnsafePracticeDataNames { get; set; }
        public List<CreateOrEditIncidentVehicleDto> Transport { get; set; }

        public int IncidentInjuryCount { get; set; }

        public int TransportCount { get; set; }
    }
}
