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

        public bool IsProcessActive { get; set; }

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
        public List<DownStreamDependencyMatrix> DownstreamDependencies { get; set; } = new List<DownStreamDependencyMatrix>();
        public List<UpStreamDependencyMatrix> UpstreamDependencies { get; set; } = new List<UpStreamDependencyMatrix>();
        public List<ExternalDependencyMatrix> ExternalDependencies { get; set; } = new List<ExternalDependencyMatrix>();
        public List<PeopleSubcategory> PeopleSubcategories { get; set; }
        public List<PeopleCustomColumnHeader> PeopleCustomColumnHeaders { get; set; }

        public List<string> PeopleTableHeaders { get; set; }
        public List<Dictionary<string, object>> PeopleTableRows { get; set; }

        public virtual string ResourcesJson { get; set; }
        public RootDto ResourceRoot { get; set; }
        // Check resouece 
        public List<DynamicSectionTable> DynamicTables { get; set; }
        public virtual string DepartmentName { get; set; }
        public int? HighestDownstreamDependencyLevel { get; set; }
        public int? HighestUpstreamDependencyLevel { get; set; }
        public int? HighestExternalDependencyLevel { get; set; }
    }



}