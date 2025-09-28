using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BIProcessDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public long? OrganizationUnitId { get; set; }

        public int? BusinessImpactId { get; set; }

        public bool IsProcessActive { get; set; }

        public virtual string DependenciesJson { get; set; }
        
        public virtual string UpstreamDependenciesJson { get; set; }
        
        public virtual string DownstreamDependenciesJson { get; set; }
        
        public virtual string ExternalDependenciesJson { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

    }
}