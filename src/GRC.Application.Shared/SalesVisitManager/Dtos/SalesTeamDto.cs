using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesTeamDto : EntityDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public bool IsTeam { get; set; }

        public long? ManagerId { get; set; }

        public DateTime? CreationTime { get; set; }

    }
}