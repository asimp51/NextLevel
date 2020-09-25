using Abp.Application.Services.Dto;
using System;

namespace GRC.Test.Dtos
{
    public class GetAllTbltestsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }



    }
}