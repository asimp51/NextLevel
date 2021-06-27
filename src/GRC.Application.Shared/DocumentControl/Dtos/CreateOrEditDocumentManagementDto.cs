
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentManagementDto : EntityDto<int?>
    {

		public string DocumentName { get; set; }
		
		
		[StringLength(DocumentManagementConsts.MaxDocumentFreeStyleLength, MinimumLength = DocumentManagementConsts.MinDocumentFreeStyleLength)]
		public string DocumentFreeStyle { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public string RecordLocation { get; set; }
		
		
		public DateTime Retention { get; set; }
		
		
		public int MediaTypeId { get; set; }
		
		
		public DateTime? EffectiveDate { get; set; }
		
		
		public string DocumentTemplateType { get; set; }
		
		
		public string FolderPath { get; set; }
		
		
		 public int? DisposalMethodId { get; set; }
		 
		 		 public int? DocumentTypeId { get; set; }
		 
		 		 public int? DocumentCategoryId { get; set; }
		 
		 		 public long? DepartmentId { get; set; }
		 
		 		 public long? Author { get; set; }
		 
		 		 public long? Approver { get; set; }
		 
		 
    }
}