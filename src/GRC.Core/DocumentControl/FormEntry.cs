using GRC.DocumentControl;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
    [Table("FormEntries")]
    public class FormEntry : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

		public virtual string FormName { get; set; }
		public virtual int? IsApproved { get; set; }


		public virtual string JsonData { get; set; }

        public virtual int FormBuilderId { get; set; }

        [ForeignKey("FormBuilderId")]
        public FormBuilder FormBuilderFk { get; set; }

    }
}