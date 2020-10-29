
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class ManagementReviewDto : EntityDto
    {
		public int MeetingType { get; set; }

		public long Department { get; set; }

		public DateTime MeetingDate { get; set; }

		public string MeetingLocation { get; set; }



    }
}