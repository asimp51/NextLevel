using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
    [Table("AutidTypeTranslates")]
    public class AutidTypeTranslate : FullAuditedEntity, IMayHaveTenant,IEntityTranslation<LTAuditType>
    {

        public virtual string AuditTypeName { get; set; }

        public virtual string Language { get; set; }

        public virtual string Description { get; set; }

        public virtual LTAuditType Core { get; set; }

        [ForeignKey("Core")]
        public virtual int CoreId { get; set; }
        public int? TenantId { get; set; }
    }
}