using Abp.Application.Services.Dto;
using System;

namespace GRC.Lookups.Dtos
{
    public class GetAllTblTeamMembersInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public long? MaxUserIdFilter { get; set; }
		public long? MinUserIdFilter { get; set; }


		 public string TblTeamTeamNameFilter { get; set; }

		 
    }
}