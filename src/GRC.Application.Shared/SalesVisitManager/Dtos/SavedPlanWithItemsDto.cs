using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SavedPlanWithItemsDto : EntityDto
    {
        public string PlanName { get; set; }

        public DateTime? WeekStartDate { get; set; }

        public DateTime? WeekEndDate { get; set; }

        public string FilterContext { get; set; }

        public int? SalesTeamId { get; set; }

        public List<WeeklyPlanGridItemDto> Items { get; set; }
    }
}
