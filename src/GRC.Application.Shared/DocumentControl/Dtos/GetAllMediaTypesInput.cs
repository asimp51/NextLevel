using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllMediaTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string MediaTypeNameFilter { get; set; }



    }
}