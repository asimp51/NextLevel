using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentManagementsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DocumentNameFilter { get; set; }

		public string DocumentFreeStyleFilter { get; set; }

		public string FilePathFilter { get; set; }

		public string RecordLocationFilter { get; set; }

		public DateTime? MaxRetentionFilter { get; set; }
		public DateTime? MinRetentionFilter { get; set; }

		public int? MaxMediaTypeIdFilter { get; set; }
		public int? MinMediaTypeIdFilter { get; set; }


		 public string DisposalMethodDisposalMethodNameFilter { get; set; }

		 		 public string DocumentTypeDocumentTypeNameFilter { get; set; }

		 		 public string DocumentCategoryDocumentCategoryNameFilter { get; set; }

		 		 public string OrganizationUnitDisplayNameFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 		 public string UserName2Filter { get; set; }

		 
    }
}