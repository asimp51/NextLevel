namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesTeamForViewDto
    {
        public SalesTeamDto SalesTeam { get; set; }

        public string UserName { get; set; }

        public long? ManagerUserId { get; set; }

        public string AreaNames { get; set; }

    }
}