using GRC.Authorization.Users.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class GetRiskForViewDto
    {
		public RiskDto Risk { get; set; }
        public List<RiskActivityDto> RiskActivities { get; set; }
        public List<UserListDto> Team { get; set; }

        public string OrganizationUnitDisplayName { get; set;}
        public RiskActivityDto RiskActivity { get; set; }
        public string UserName { get; set; }
        public string ToolName { get; set; }

        public List<RiskDto> Risks { get; set; }

    }
}