using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SavedPlanWithItemsDto : EntityDto
    {
        public string PlanName { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string FilterContext { get; set; }

        public int? SalesTeamId { get; set; }

        public long? UserId { get; set; }

        public List<WeeklyPlanGridItemDto> Items { get; set; }
    }
}
