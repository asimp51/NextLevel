using Abp.Application.Services.Dto;
using System;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetAllFollowUpsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxObjectiveIdFilter { get; set; }
		public int? MinObjectiveIdFilter { get; set; }

		public string CommentsFilter { get; set; }

		public string FilePathFilter { get; set; }

		public DateTime? MaxNextFollowUpDateFilter { get; set; }
		public DateTime? MinNextFollowUpDateFilter { get; set; }

		public long? MaxCommentedByFilter { get; set; }
		public long? MinCommentedByFilter { get; set; }

		public int? MaxProgressFilter { get; set; }
		public int? MinProgressFilter { get; set; }



    }
}