
using System;
using Abp.Application.Services.Dto;

namespace GRC.Lookups.Dtos
{
    public class TblTeamMemberDto : EntityDto
    {
		public long UserId { get; set; }


		 public int? TblTeamId { get; set; }

		 
    }
}