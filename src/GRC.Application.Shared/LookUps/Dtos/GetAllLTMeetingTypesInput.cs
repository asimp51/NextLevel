using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllLTMeetingTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string MeetingTypeNameFilter { get; set; }



    }
}