namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesWeeklyPlanForViewDto
    {
        public SalesWeeklyPlanDto SalesWeeklyPlan { get; set; }

        public string UserName { get; set; }

        public string TeamName { get; set; }

        public int ItemCount { get; set; }

    }
}