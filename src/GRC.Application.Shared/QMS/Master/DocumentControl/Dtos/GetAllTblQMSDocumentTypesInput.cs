using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class GetAllTblQMSDocumentTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DocumentTypeNameFilter { get; set; }



    }
}