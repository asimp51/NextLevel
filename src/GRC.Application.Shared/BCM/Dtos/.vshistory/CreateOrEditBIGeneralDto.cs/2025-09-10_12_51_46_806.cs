using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBIGeneralDto : EntityDto<int?>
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

        public virtual string DependencyType { get; set; }

        public virtual string DependencyDescription { get; set; }

        public virtual string Comments { get; set; }

        public virtual string Processes { get; set; }

        public virtual string Activity { get; set; }

        public virtual string Vendors { get; set; }

        public virtual string UpDepartments { get; set; }

        public virtual string DNDepartments { get; set; }

        public virtual string EActivity { get; set; }

        public virtual string UActivity { get; set; }

        public virtual string DActivity { get; set; }

        public virtual string EComments { get; set; }

        public virtual string DComments { get; set; }

        public virtual string UComments { get; set; }

        public int[] VendorsList { get; set; }
        public long[] DepartmentList { get; set; }
        public long[] DepartmentList1 { get; set; }
        public int[] UpProcessesList { get; set; }
        public int[] DownProcessesList { get; set; }

        public virtual string Rationale { get; set; }

        public virtual string RTO { get; set; }
        public virtual string MTPD { get; set; }
        public virtual string MBCO { get; set; }

        public virtual string WorsePossibleTimeOfDisruption { get; set; }
        
        public virtual string UpProcesses { get; set; }
        public virtual string DNProcesses { get; set; }
        public virtual string ResourcesJson { get; set; }
        public virtual string ImpactMatrix { get; set; }
        public virtual string DependenciesJson { get; set; }

        public virtual string UpstreamDependenciesJson { get; set; }

        public virtual string DownstreamDependenciesJson { get; set; }
    }


    public class DependencyNodeDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Subtitle { get; set; }
        public string Type { get; set; } // "internal" or "external"
        public int Layer { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class DependencyLinkDto
    {
        public string Source { get; set; }
        public string Target { get; set; }
        public string Type { get; set; } // "upstream", "downstream", "external"
    }

    public class DependencyDataDto
    {
        public List<DependencyNodeDto> Nodes { get; set; }
        public List<DependencyLinkDto> Links { get; set; }
    }

    public class ProcessDependencyInputDto
    {
        public int? ProcessId { get; set; }
        public string ProcessName { get; set; }
    }
}