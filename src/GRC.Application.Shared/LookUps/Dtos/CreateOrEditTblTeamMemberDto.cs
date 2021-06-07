
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Lookups.Dtos
{
    public class CreateOrEditTblTeamMemberDto : EntityDto<int?>
    {

		public long UserId { get; set; }
		
		
		 public int? TblTeamId { get; set; }
		 
		 
    }
}