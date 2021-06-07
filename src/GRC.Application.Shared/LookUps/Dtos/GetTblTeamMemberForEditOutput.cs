using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Lookups.Dtos
{
    public class GetTblTeamMemberForEditOutput
    {
		public CreateOrEditTblTeamMemberDto TblTeamMember { get; set; }

		public string TblTeamTeamName { get; set;}


    }
}