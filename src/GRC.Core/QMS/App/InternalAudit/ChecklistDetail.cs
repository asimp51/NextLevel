using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;
using GRC.InternalAudit;

namespace GRC.QMS.App.InternalAudit
{
	[Table("ChecklistDetails")]
    public class ChecklistDetail : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public int? ParentId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }
        [Required]
		public virtual string ChecklistName { get; set; }
		
		[Required]
		public virtual string Description { get; set; }
		public virtual bool IsProcess { get; set; }
		public virtual bool IsClause { get; set; }

		public virtual string FilePath { get; set; }

		/// <summary>
		/// JSON data containing the complete checklist structure with departments, processes, and questions
		/// </summary>
		public virtual string JsonData { get; set; }

		/// <summary>
		/// JSON data containing default report settings (which sections to include/exclude in reports)
		/// Example: {"header":true,"details":true,"summary":true,"questions":true,"notes":true,"media":true,"actions":true,"signatures":true,"footer":true}
		/// </summary>
		public virtual string ReportSettings { get; set; }

		public virtual List<ChecklistMaster> ChecklistMasters { get; set; }

	}
}