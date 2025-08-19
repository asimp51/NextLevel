using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class CreateOrEditSalesTeamMemberDto : EntityDto<int?>
    {

        public string Role { get; set; }

        public long UserId { get; set; }

        public int SalesTeamId { get; set; }

    }
}