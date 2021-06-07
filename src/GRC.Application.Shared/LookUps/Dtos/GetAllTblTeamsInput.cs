using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllTblTeamsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string TeamNameFilter { get; set; }



    }
}