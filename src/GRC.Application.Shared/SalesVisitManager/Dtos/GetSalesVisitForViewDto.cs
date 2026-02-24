using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesVisitForViewDto
    {
        public SalesVisitDto SalesVisit { get; set; }

        public string UserName { get; set; }

        public string SalesCompanyName { get; set; }

        public int ChildCount { get; set; }

        public int? CompanyPipelineStatus { get; set; }

        public int? InterestLevel { get; set; }

        public DateTime? LastVisitDate { get; set; }

        public int OpenTaskCount { get; set; }

        public int ReminderCount { get; set; }

    }
}