using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesTeamUserLookupTableDto
    {
        public long Id { get; set; }

        public string DisplayName { get; set; }

        public string AreaNames { get; set; }
    }
}