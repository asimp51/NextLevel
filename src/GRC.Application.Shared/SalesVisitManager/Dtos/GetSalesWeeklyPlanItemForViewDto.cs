namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesWeeklyPlanItemForViewDto
    {
        public SalesWeeklyPlanItemDto SalesWeeklyPlanItem { get; set; }

        public string SalesVisitNotes { get; set; }

        public string SalesWeeklyPlanNotes { get; set; }

        public string SalesCompanyName { get; set; }

    }
}