using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
	[Table("DocumentManagements")]
    public class DocumentManagement : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int DocumentTypeId { get; set; }
		
		public virtual string DocumentName { get; set; }
		
		public virtual int DocumentCategoryId { get; set; }
		
		public virtual long DepartmentId { get; set; }
		
		public virtual long Author { get; set; }
		
		public virtual long Approver { get; set; }
		
		[StringLength(DocumentManagementConsts.MaxDocumentFreeStyleLength, MinimumLength = DocumentManagementConsts.MinDocumentFreeStyleLength)]
		public virtual string DocumentFreeStyle { get; set; }
		
		public virtual string FilePath { get; set; }
		
		public virtual string RecordLocation { get; set; }
		
		public virtual DateTime Retention { get; set; }
		
		public virtual int MediaTypeId { get; set; }
		
		public virtual DateTime? EffectiveDate { get; set; }
		
		public virtual string DocumentTemplateType { get; set; }
		
		public virtual string FolderPath { get; set; }
		

    }
}