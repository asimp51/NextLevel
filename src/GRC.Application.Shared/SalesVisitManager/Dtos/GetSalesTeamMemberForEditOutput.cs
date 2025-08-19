using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesTeamMemberForEditOutput
    {
        public CreateOrEditSalesTeamMemberDto SalesTeamMember { get; set; }

        public string UserName { get; set; }

        public string SalesTeamName { get; set; }

    }
}