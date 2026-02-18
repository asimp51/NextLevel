using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SavedPlanLookupDto : EntityDto
    {
        public string PlanName { get; set; }

        public DateTime? WeekStartDate { get; set; }

        public DateTime? WeekEndDate { get; set; }

        public string FilterContext { get; set; }

        public int ItemCount { get; set; }

        public DateTime CreationTime { get; set; }
    }
}
