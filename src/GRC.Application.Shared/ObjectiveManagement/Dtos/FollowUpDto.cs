
using System;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class FollowUpDto : EntityDto
    {
		public int ObjectiveId { get; set; }

		public string Comments { get; set; }

		public string FilePath { get; set; }

		public DateTime NextFollowUpDate { get; set; }

		public long CommentedBy { get; set; }

		public int Progress { get; set; }



    }
}