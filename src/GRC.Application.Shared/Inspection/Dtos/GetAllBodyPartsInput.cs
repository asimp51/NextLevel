using Abp.Application.Services.Dto;
using System;

namespace GRC.Inspection.Dtos
{
    public class GetAllBodyPartsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string BodyNameFilter { get; set; }



    }
}