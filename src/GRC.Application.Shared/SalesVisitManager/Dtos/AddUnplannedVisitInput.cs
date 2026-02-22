using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class AddUnplannedVisitInput
    {
        public int SalesCompanyId { get; set; }

        public DateTime PlannedDate { get; set; }

        public string Notes { get; set; }
    }
}
