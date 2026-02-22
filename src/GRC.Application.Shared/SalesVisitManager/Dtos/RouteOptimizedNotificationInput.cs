namespace GRC.SalesVisitManager.Dtos
{
    public class RouteOptimizedNotificationInput
    {
        public int? SalesTeamId { get; set; }

        public string DayLabel { get; set; }

        public string RouteText { get; set; }

        public string GoogleMapsUrl { get; set; }

        public double TotalDistanceKm { get; set; }

        public int TotalDurationMin { get; set; }

        public int TotalStops { get; set; }
    }
}
