using Abp.Application.Services.Dto;
using System;

namespace GRC.CAR.Dtos
{
    public class GetAllFiveWhiesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string QuestionFilter { get; set; }

		public int? MaxParentIdFilter { get; set; }
		public int? MinParentIdFilter { get; set; }

		public string CodeFilter { get; set; }

		public string ColorFilter { get; set; }



    }
}