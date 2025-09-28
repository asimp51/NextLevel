using Abp.Organizations;
using GRC.BCM;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.RiskManagement;
using System.Collections.Generic;

namespace GRC.BCM
{
    [Table("BIProcesses")]
    public class BIProcess : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Title { get; set; }

        public virtual string Description { get; set; }

        public virtual long? OrganizationUnitId { get; set; }

        public virtual bool IsProcessActive { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

        public virtual int? BusinessImpactId { get; set; }

        [ForeignKey("BusinessImpactId")]
        public BusinessImpact BusinessImpactFk { get; set; }

        public virtual List<BIGeneral> BIGenerals { get; set; }

        public virtual List<BIVendor> BIVendors { get; set; }
        public virtual string DependenciesJson { get; set; }


        public virtual string UpstreamDependenciesJson { get; set; }
        
        public virtual string DownstreamDependenciesJson { get; set; }
        public virtual string ExternalDependenciesJson { get; set; }


    }
}