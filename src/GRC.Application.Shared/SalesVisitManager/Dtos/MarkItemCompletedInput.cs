namespace GRC.SalesVisitManager.Dtos
{
    public class MarkItemCompletedInput
    {
        public int Id { get; set; }

        public int? SalesVisitId { get; set; }

        public int? SalesCompanyId { get; set; }
    }
}
