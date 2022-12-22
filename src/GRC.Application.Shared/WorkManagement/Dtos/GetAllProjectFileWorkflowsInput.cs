using Abp.Application.Services.Dto;
using System;

namespace GRC.WorkManagement.Dtos
{
    public class GetAllProjectFileWorkflowsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string CommentFilter { get; set; }

		public int? MaxStatusFilter { get; set; }
		public int? MinStatusFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string ProjectFileFileNameFilter { get; set; }

		 
    }
}