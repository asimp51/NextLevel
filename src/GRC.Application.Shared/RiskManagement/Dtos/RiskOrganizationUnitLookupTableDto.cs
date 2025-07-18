using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskOrganizationUnitLookupTableDto
    {
		public long Id { get; set; }

		public string DisplayName { get; set; }
        public int ProcessCount { get; set; }
        public string TBIProcessTitle { get; set; }
    }
}