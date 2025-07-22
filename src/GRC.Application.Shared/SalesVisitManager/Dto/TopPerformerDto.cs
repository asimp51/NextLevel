namespace GRC.SalesVisitManager.Dto
{
    public class TopPerformerDto
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public int TotalVisits { get; set; }
        public int AverageOutcome { get; set; }
        public int UniqueCompanies { get; set; }
        public double CompletionRate { get; set; }
        public int Ranking { get; set; }
        public string TeamName { get; set; }
    }
}