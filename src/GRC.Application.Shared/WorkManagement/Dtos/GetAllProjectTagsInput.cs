using Abp.Application.Services.Dto;
using System;

namespace GRC.WorkManagement.Dtos
{
    public class GetAllProjectTagsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string TagFilter { get; set; }


		 public string ProjectNameFilter { get; set; }

		 
    }
}