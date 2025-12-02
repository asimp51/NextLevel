using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BIGeneralDto : EntityDto
    {
        public string Description { get; set; }

        public string PeakPeriod { get; set; }

        public string MinimumLevel { get; set; }

        public string PrimaryLocation { get; set; }

        public int? IsRemoteWorkPosibble { get; set; }

        public string Teams { get; set; }

        public int? FTEMax { get; set; }

        public int? FTEMin { get; set; }

        public long? ProcessOwner { get; set; }

        public int? BIProcessId { get; set; }
        public string DependencyType { get; set; }

        public string DependencyDescription { get; set; }

        public string Comments { get; set; }

        public string Processes { get; set; }

        public string Activity { get; set; }

        public string Vendors { get; set; }

        public string UpDepartments { get; set; }

        public string DNDepartments { get; set; }

        public string EActivity { get; set; }

        public string UActivity { get; set; }

        public string DActivity { get; set; }

        public string EComments { get; set; }

        public string DComments { get; set; }

        public string UComments { get; set; }
        public virtual string RTO { get; set; }
        public virtual string MTPD { get; set; }
        public virtual string MBCO { get; set; }
        public virtual string Rationale { get; set; }
        public virtual string WorsePossibleTimeOfDisruption { get; set; }
        public virtual string UpProcesses { get; set; }
        public virtual string DNProcesses { get; set; }
        public virtual string ResourcesJson { get; set; }
        public virtual string ImpactMatrix { get; set; }
        public virtual string DependenciesJson { get; set; }
        public virtual string UpstreamDependenciesJson { get; set; }
        public virtual string DownstreamDependenciesJson { get; set; }
        public virtual string ExternalDependenciesJson { get; set; }

    }
}