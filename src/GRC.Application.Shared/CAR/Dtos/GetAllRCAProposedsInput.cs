using Abp.Application.Services.Dto;
using System;

namespace GRC.CAR.Dtos
{
    public class GetAllRCAProposedsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string CorrectiveActionNCDescriptionFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}