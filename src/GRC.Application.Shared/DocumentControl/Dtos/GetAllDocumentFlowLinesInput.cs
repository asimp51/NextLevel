using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentFlowLinesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }



    }
}