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

        public virtual string ExternalDependenciesJson { get; set; }

        public virtual string Services { get; set; }
    }


    // DTO for the complex nested structure
    public class ComplexDependenciesDto
    {
        public DependenciesContainer Dependencies { get; set; }
    }

    public class DependenciesContainer
    {
        public List<DepartmentProcessesDto> Upstream { get; set; }
        public List<DepartmentProcessesDto> Downstream { get; set; }
        public List<ExternalDependencyDto> External { get; set; }
    }

    public class DepartmentProcessesDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public List<ProcessDetailDto> Processes { get; set; }
    }

    public class ProcessDetailDto
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public int DependencyLevel { get; set; }
        public string DependencyLevelName { get; set; }
    }
    public class ExternalDependencyDto
    {
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string ServiceName { get; set; }
        public int DependencyLevel { get; set; }
        public string Type { get; set; } = "External";
    }
    public class UpstreamDependencyDto
    {
        public int ProcessId { get; set; }
        public string ProcessTitle { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DependencyLevel { get; set; }
        public string Type { get; set; } = "Upstream";
    }

    public class DownstreamDependencyDto
    {
        public int ProcessId { get; set; }
        public string ProcessTitle { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DependencyLevel { get; set; }
        public string Type { get; set; } = "Downstream";
    }

    public class ProcessDependencyResponseDto
    {
        public string MainProcessName { get; set; }
        public int MainProcessId { get; set; }
        public string MainProcessDepartment { get; set; }
        public List<ExternalDependencyDto> ExternalDependencies { get; set; } = new List<ExternalDependencyDto>();
        public List<UpstreamDependencyDto> UpstreamDependencies { get; set; } = new List<UpstreamDependencyDto>();
        public List<DownstreamDependencyDto> DownstreamDependencies { get; set; } = new List<DownstreamDependencyDto>();
    }
}