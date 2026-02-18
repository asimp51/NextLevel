using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class CreateOrEditSalesTeamDto : EntityDto<int?>
    {

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public bool IsTeam { get; set; }

        public int? SalesAreaId { get; set; }

        public long? ManagerId { get; set; }

        public List<long> MemberUserIds { get; set; }

    }
}