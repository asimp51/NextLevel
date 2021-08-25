using Abp.Application.Services.Dto;
using System;

namespace GRC.Test.Dtos
{
    public class GetAllTestersInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DescriptionFilter { get; set; }

		public string ColorFilter { get; set; }

		public string CodeFilter { get; set; }

		public int? MaxParentIdFilter { get; set; }
		public int? MinParentIdFilter { get; set; }



    }
}