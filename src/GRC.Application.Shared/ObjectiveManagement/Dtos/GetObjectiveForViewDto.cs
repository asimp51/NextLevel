using System.Collections.Generic;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetObjectiveForViewDto
    {
		public ObjectiveDto Objective { get; set; }

		public string ObjectiveLevelLevelName { get; set;}
        public string ObjectiveLevelProjectName { get; set; }

        public string ParentName { get; set; }

        public string OrganizationUnitDisplayName { get; set;}

		public string UserName { get; set;}
        public string UserName3 { get; set; }
        public int? StrategicObjectivesCount { get; set; }
        public int? SpaceId { get; set; }


        public string TblTeamTeamName { get; set;}

		public List<long> TblTeamId { get; set; }
		public List<ObjectiveDto> Objectives { get; set; }
        public List<CreateOrEditObjectiveDto> KeyResults { get; set; } = new List<CreateOrEditObjectiveDto>();

    }
}