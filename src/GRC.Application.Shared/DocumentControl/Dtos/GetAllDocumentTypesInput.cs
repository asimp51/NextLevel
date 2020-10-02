using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DocumentTypeNameFilter { get; set; }



    }
}