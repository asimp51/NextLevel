using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class AddUnplannedVisitInput
    {
        public int PlanId { get; set; }

        public int? SalesCompanyId { get; set; }

        public DateTime PlannedDate { get; set; }

        public int Count { get; set; }

        public string Notes { get; set; }

        public bool IsCompleted { get; set; }
    }
}
