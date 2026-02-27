using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesTeamLookupDto : EntityDto
    {
        public string DisplayName { get; set; }

        public bool IsTeam { get; set; }

        public int? SalesAreaId { get; set; }

        public long? UserId { get; set; }

        public string AreaNames { get; set; }
    }
}
