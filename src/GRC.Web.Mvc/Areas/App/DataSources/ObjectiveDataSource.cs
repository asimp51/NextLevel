using DevExpress.DataAccess.ObjectBinding;
using GRC.MRM.Dtos;
using GRC.ObjectiveManagement.Dtos;
using GRC.Sessions.Dto;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Objective")]
    [HighlightedClass]
    public class ObjectiveDataSource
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
}
