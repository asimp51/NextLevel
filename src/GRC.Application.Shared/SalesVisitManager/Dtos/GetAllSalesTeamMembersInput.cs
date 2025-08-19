using Abp.Application.Services.Dto;
using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllSalesTeamMembersInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string RoleFilter { get; set; }

        public string UserNameFilter { get; set; }

        public string SalesTeamNameFilter { get; set; }

    }
}