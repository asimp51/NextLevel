using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentManagementReviewersInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }



    }
}