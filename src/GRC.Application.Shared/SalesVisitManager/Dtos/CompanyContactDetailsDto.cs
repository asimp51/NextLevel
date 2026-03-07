namespace GRC.SalesVisitManager.Dtos
{
    public class CompanyContactDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WebAddress { get; set; }
        public string ContactsJson { get; set; }
        public string ContactPerson { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int? PipelineStatus { get; set; }
        public string LatestServicesJson { get; set; }
    }
}
