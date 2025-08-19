using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesTeamForEditOutput
    {
        public CreateOrEditSalesTeamDto SalesTeam { get; set; }

        public string UserName { get; set; }

    }
}