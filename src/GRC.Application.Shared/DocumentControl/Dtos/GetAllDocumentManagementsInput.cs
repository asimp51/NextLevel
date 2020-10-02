using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentManagementsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxDocumentTypeIdFilter { get; set; }
		public int? MinDocumentTypeIdFilter { get; set; }

		public string DocumentNameFilter { get; set; }

		public int? MaxDocumentCategoryIdFilter { get; set; }
		public int? MinDocumentCategoryIdFilter { get; set; }

		public long? MaxDepartmentIdFilter { get; set; }
		public long? MinDepartmentIdFilter { get; set; }

		public long? MaxAuthorFilter { get; set; }
		public long? MinAuthorFilter { get; set; }

		public long? MaxReviewerFilter { get; set; }
		public long? MinReviewerFilter { get; set; }

		public long? MaxApproverFilter { get; set; }
		public long? MinApproverFilter { get; set; }

		public string DocumentFreeStyleFilter { get; set; }

		public string FilePathFilter { get; set; }

		public string RecordLocationFilter { get; set; }

		public DateTime? MaxRetentionFilter { get; set; }
		public DateTime? MinRetentionFilter { get; set; }

		public int? MaxMediaTypeIdFilter { get; set; }
		public int? MinMediaTypeIdFilter { get; set; }



    }
}