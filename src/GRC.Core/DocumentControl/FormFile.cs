using GRC.DocumentControl;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
    [Table("FormFiles")]
    public class FormFile : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual long FileSize { get; set; }

        public virtual byte[] Bytes { get; set; }

        public virtual string ContentType { get; set; }

        public virtual int? FormEntryId { get; set; }

        [ForeignKey("FormEntryId")]
        public FormEntry FormEntryFk { get; set; }

    }
}