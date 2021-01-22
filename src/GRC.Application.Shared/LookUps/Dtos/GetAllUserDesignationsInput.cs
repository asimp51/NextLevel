using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllUserDesignationsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string LTDesignationDesignationTitleFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}