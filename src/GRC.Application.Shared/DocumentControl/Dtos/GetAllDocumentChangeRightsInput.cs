using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllDocumentChangeRightsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }



    }
}