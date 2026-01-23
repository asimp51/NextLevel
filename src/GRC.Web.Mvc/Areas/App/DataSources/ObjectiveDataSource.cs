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
        public int Id { get; set; }
        public string Description { get; set; }
        public virtual bool IsLinked { get; set; }
        public virtual bool Favorite { get; set; }
        public bool IsArchieve { get; set; }
        public int? LinkedObjectiveType { get; set; }

        public string AutoCode { get; set; }

        public string Score { get; set; }

        public string ObjectivePeriod { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public int? IsQuarterly { get; set; }

        public int? Progress { get; set; } = 0;


        public int? IsTeam { get; set; }


        public int? ObjectiveLevelId { get; set; }

        public long? OrganizationUnitId { get; set; }

        public long? UserId { get; set; }

        public int? TeamId { get; set; }
        public virtual string Title { get; set; }

        public virtual int? ResultType { get; set; }

        public virtual string ResultTypeName { get; set; }

        public virtual string StartValue { get; set; }

        public virtual string TargetValue { get; set; }

        public virtual int? Status { get; set; }


        public virtual DateTime? DueDate { get; set; }
        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }
        public virtual int? Duration { get; set; }


        public virtual long? AssignedTo { get; set; }

        public virtual string AssignedToName { get; set; }

        private static SelectListGroup Percent { get; } = new SelectListGroup() { Name = "Percent" };
        private static SelectListGroup Currency { get; } = new SelectListGroup() { Name = "Currency" };
        private static SelectListGroup Units { get; } = new SelectListGroup() { Name = "Units" };

        public List<SelectListItem> ResultTypeList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "%", Group = Percent },
        new SelectListItem { Value = "2", Text = "$", Group = Currency },
        new SelectListItem { Value = "3", Text = "€", Group = Currency },
        new SelectListItem { Value = "4", Text = "£", Group = Currency },
        new SelectListItem { Value = "5", Text = "¥", Group = Currency },
        new SelectListItem { Value = "6", Text = "USD", Group = Currency },
        new SelectListItem { Value = "7", Text = "EUR", Group = Currency},
        new SelectListItem { Value = "8", Text = "GBP", Group = Currency },
        new SelectListItem { Value = "9", Text = "dollars", Group = Currency },
        new SelectListItem { Value = "10", Text = "euros", Group = Currency },
        new SelectListItem { Value = "11", Text = "pounds", Group = Currency },
        new SelectListItem { Value = "12", Text = "answers", Group = Units },
        new SelectListItem { Value = "13", Text = "articles", Group = Units },
        new SelectListItem { Value = "14", Text = "clients", Group = Units },
        new SelectListItem { Value = "15", Text = "items", Group = Units },
        new SelectListItem { Value = "16", Text = "meetings#", Group = Units },
        new SelectListItem { Value = "17", Text = "NPS", Group = Units },
        new SelectListItem { Value = "18", Text = "people", Group = Units },
        new SelectListItem { Value = "19", Text = "persons", Group = Units },
        new SelectListItem { Value = "20", Text = "posts", Group = Units },
        new SelectListItem { Value = "21", Text = "projects", Group = Units },
        new SelectListItem { Value = "22", Text = "signups", Group = Units },
        new SelectListItem { Value = "23", Text = "trials", Group = Units },
        new SelectListItem { Value = "24", Text = "visitors", Group = Units },
                new SelectListItem { Value = "25", Text = "Other"},

    };

        public virtual int? ParentId { get; set; }


        public virtual int? LookAhead { get; set; }
        public virtual List<ObjectiveDto> KeyResult { get; set; }

        public virtual List<ObjectiveDto> KeyResults { get; set; } = new List<ObjectiveDto>();

        public List<GRC.MRM.Dtos.TodolistDto> Tasks { get; set; }

        public List<ObjectiveDto> Children { get; set; }
        public string ObjectiveLevelLevelName { get; set; }
        public string OrganizationUnitDisplayName { get; set; }

        public string UserName3 { get; set; }
        public string TblTeamTeamName { get; set; }
        public string TblMember { get; set; }
        public long LogoUserId { get; set; }
        public int LogoTenantId { get; set; }
        public List<string> LinkedobjectImage { get; set; }
        public List<LinkedImageDto> LinkedobjectImage1 { get; set; } = new List<LinkedImageDto>();
        public List<TaskStatusReportDto> TasksWithCount { get; set; } = new List<TaskStatusReportDto>();
        public List<LinkedObjectDocumentVault> LinkedObjectDocumentVaults { get; set; } = new List<LinkedObjectDocumentVault>();
        public virtual List<ObjectiveDto> MindMap { get; set; } = new List<ObjectiveDto>();
        public string KeyDevProgress { get; set; }
    }
}
