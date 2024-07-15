using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.InternalAudit;
using System.Collections.Generic;

namespace GRC.DocumentControl
{
    [Table("FormBuilders")]
    public class FormBuilder : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }
        public int? LocationId { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        public virtual string FormName { get; set; }

        public virtual string FormDescription { get; set; }

        public virtual string JsonData { get; set; }

        public virtual int? IsApproved { get; set; }
        public virtual int? Type { get; set; }
        public virtual bool Favorite { get; set; }


        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

        public virtual int? RecordGroupTypeId { get; set; }

        [ForeignKey("RecordGroupTypeId")]
        public RecordGroupType RecordGroupTypeFk { get; set; }

        public virtual byte[] Bytes { get; set; }

		public virtual string ContentType { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual long FileSize { get; set; }
        public virtual List<FormEntry> FormEntries { get; set; }


    }
}