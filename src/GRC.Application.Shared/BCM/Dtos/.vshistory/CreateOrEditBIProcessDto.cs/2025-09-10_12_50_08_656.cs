using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBIProcessDto : EntityDto<int?>
    {
        public List<CreateOrEditBIProcessDto> BIProcesses { get; set; }
        public List<CreateOrEditBIVendorDto> Vendor { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int? OrganizationUnitId { get; set; }
        public int? BusinessImpactId { get; set; }

        public virtual List<BIGeneralDto> BIGenerals { get; set; }

        public virtual List<BIVendorDto> BIVendors { get; set; }
        public virtual string RTO { get; set; }
        public virtual string MTPD { get; set; }
        public virtual string MBCO { get; set; }
        
        public virtual string DependenciesJson { get; set; }
        
        public virtual string UpstreamDependenciesJson { get; set; }
        
        public virtual string DownstreamDependenciesJson { get; set; }
        
        public virtual string ExternalDependenciesJson { get; set; }
        
        // Department list properties for dependency modal
        public long[] DepartmentList { get; set; }
        public long[] DNDepartments { get; set; }
        
        // Vendor list property for external dependencies
        public int[] VendorsList { get; set; }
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