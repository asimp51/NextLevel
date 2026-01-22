using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetObjectiveReportDto
    {
        public ObjectiveDto Objective { get; set; }

        public string ObjectiveLevelLevelName { get; set; }
        public string ObjectiveLevelProjectName { get; set; }

        public string ParentName { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string UserName { get; set; }
        public string UserName3 { get; set; }
        public int? StrategicObjectivesCount { get; set; }
        public int? SpaceId { get; set; }

        public string TblTeamTeamName { get; set; }

        public List<long> TblTeamId { get; set; }
        public List<ObjectiveDto> Objectives { get; set; }
        public List<TaskStatusReportDto> Tasks { get; set; } = new List<TaskStatusReportDto>();

        // Add this for hierarchical structure
        public List<GetObjectiveReportDto> KeyResults { get; set; } = new List<GetObjectiveReportDto>();
    }

    public class TaskStatusReportDto
    {
        public int Status { get; set; }
        public string StatusName { get; set; }
        public int Count { get; set; }
    }
    public class LinkedImageDto
    {
        public int Id { get; set; }
        public int LinkedObjectiveId { get; set; }
        public string LinkedObjectiveImageId { get; set; }
        

    }
    public class DocumentVault
    {
        public int Id { get; set; }
        public string FileName { get; set; }

    }
}

