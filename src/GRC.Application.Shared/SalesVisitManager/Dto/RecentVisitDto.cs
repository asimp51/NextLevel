using System;

namespace GRC.SalesVisitManager.Dto
{
    public class RecentVisitDto
    {
        public DateTime VisitDate { get; set; }
        public string SalesUserName { get; set; }
        public string CompanyName { get; set; }
        public int Outcome { get; set; }
        public string Services { get; set; }
        public string Notes { get; set; }
        public string VisitType { get; set; }
    }
}