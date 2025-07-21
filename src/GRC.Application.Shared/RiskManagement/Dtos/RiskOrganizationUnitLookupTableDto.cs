using Abp.Application.Services.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class RiskOrganizationUnitLookupTableDto
    {
		public long Id { get; set; }

		public string DisplayName { get; set; }
        public int ProcessCount { get; set; }
        public List<processsDto> TBIProcessTitles { get; set; }
    }
    public class processsDto
    {
        public long ProcessId { get; set; }
        public long? OrganizationalUnitId { get; set; }

        public string TBIProcessTitle { get; set; }
        //public int ProcessId { get; set; }
    }
}