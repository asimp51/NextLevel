using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
    [Table("AutidTypeTranslates")]
    public class AutidTypeTranslate : FullAuditedEntity
    {

        public virtual string AuditTypeName { get; set; }

        public virtual string LanguageCode { get; set; }

        public virtual string Description { get; set; }

        public virtual int? AuditTypeId { get; set; }

        [ForeignKey("AuditTypeId")]
        public LTAuditType AuditTypeFk { get; set; }

    }
}