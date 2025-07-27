using GRC.MOC;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.MOC
{
    [Table("MOCSubCategories")]
    [Audited]
    public class MOCSubCategory : AuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Title { get; set; }

        public virtual string Description { get; set; }

        public virtual int? MOCCategoryId { get; set; }

        [ForeignKey("MOCCategoryId")]
        public MOCCategory MOCCategoryFk { get; set; }

    }
}