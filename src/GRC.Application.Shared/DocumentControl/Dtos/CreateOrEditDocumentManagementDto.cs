
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentManagementDto : EntityDto<int?>
    {

		public string DocumentName { get; set; }
		
		
		public string DocumentFreeStyle { get; set; }


		public string FilePath { get; set; }
		
		
		public string RecordLocation { get; set; }
		
		
		public DateTime Retention { get; set; }
		
		
		public int MediaTypeId { get; set; }
		
		
		public DateTime? EffectiveDate { get; set; }
		
		
		public string DocumentTemplateType { get; set; }
		public virtual string Purpose { get; set; }
		public virtual string Scope { get; set; }
		public virtual string ProcessOwner { get; set; }

		public string FolderPath { get; set; }
		
		
		 public int? DisposalMethodId { get; set; }
		 
		 		 public int? DocumentTypeId { get; set; }
		 
		 		 public int? DocumentCategoryId { get; set; }
		 
		 		 public long? DepartmentId { get; set; }
		 
		 		 public long? Author { get; set; }
		 
		 		 public long? Approver { get; set; }
		public List<long> MemberedReviewer { get; set; }


		public List<long> MemberedViewer { get; set; }

		public List<long> MemberedEditor { get; set; }

	}
}