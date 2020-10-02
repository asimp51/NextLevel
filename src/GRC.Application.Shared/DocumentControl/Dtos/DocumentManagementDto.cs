
using System;
using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class DocumentManagementDto : EntityDto
    {
		public int DocumentTypeId { get; set; }

		public string DocumentName { get; set; }

		public int DocumentCategoryId { get; set; }

		public long DepartmentId { get; set; }

		public long Author { get; set; }

		public long Reviewer { get; set; }

		public long Approver { get; set; }

		public string DocumentFreeStyle { get; set; }

		public string FilePath { get; set; }

		public string RecordLocation { get; set; }

		public DateTime Retention { get; set; }

		public int MediaTypeId { get; set; }



    }
}