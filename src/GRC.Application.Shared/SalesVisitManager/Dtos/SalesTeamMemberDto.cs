using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesTeamMemberDto : EntityDto
    {
        public string Role { get; set; }

        public long UserId { get; set; }

        public int SalesTeamId { get; set; }

    }
}