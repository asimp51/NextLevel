using GRC.SalesVisitManager;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.SalesVisitManager
{
    [Table("SalesCompanies")]
    [Audited]
    public class SalesCompany : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        [Required]
        public virtual string Name { get; set; }

        public virtual string Address { get; set; }

        public virtual string ContactPerson { get; set; }

        public virtual string Designation { get; set; }

        public virtual string Phone { get; set; }

        public virtual string Email { get; set; }

        public virtual int? InterestLevel { get; set; }

        public virtual double? Latitude { get; set; }

        public virtual double? Longitude { get; set; }

        public virtual DateTime? LastVisitDate { get; set; }

        public virtual string Notes { get; set; }

        public virtual string WebAddress { get; set; }

        public virtual string ContactsJson { get; set; }

        public virtual bool IsActive { get; set; }

        public virtual int? PipelineStatus { get; set; }

        public virtual int? SalesAreaId { get; set; }

        [ForeignKey("SalesAreaId")]
        public SalesArea SalesAreaFk { get; set; }

        public virtual int? SalesCompanyTypeId { get; set; }

        [ForeignKey("SalesCompanyTypeId")]
        public SalesCompanyType SalesCompanyTypeFk { get; set; }

    }
}