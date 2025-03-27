using DevExpress.DataAccess.ObjectBinding;
using GRC.InternalAudit.Dtos;
using GRC.InternalAudit;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using GRC.Inspection;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Authorization.Users.Dto;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("TodoList")]
    [HighlightedClass]
    public class TodoDataSource
    {
        //public TodolistDto Todolist { get; set; }
        //public List<long?> UserIds { get; set; }
        //public List<UserListDto> Assignees { get; set; }
        //public int SubTaskCount { get; set; }
        //public int FileAttachedCount { get; set; }
        //public int CommentCount { get; set; }
        //public string UserName { get; set; }
        public string Title { get; set; }
        public string AutoCode { get; set; }
        public int? TenantId { get; set; }

        public virtual DateTime? Completiondate { get; set; }
        public int? ParentId { get; set; }
        public string Description { get; set; }

        public DateTime? DueDate { get; set; }

        public int? ModuleId { get; set; }
        public int? MasterRecordId { get; set; }
        public virtual int? Priority { get; set; }

        public string PriorityName { get; set; }

        public int? Progress { get; set; }
        public int? Status { get; set; }

        public bool IsCompleted { get; set; }

        public string AssigneeName { get; set; }

        public long? AssignedTo { get; set; }

        public virtual string FilePath { get; set; }
        public virtual string StatusName { get; set; }
        public int SubTaskCount { get; set; }
        public int FileAttachedCount { get; set; }
        public int CommentCount { get; set; }
        public string UserName { get; set; }
        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }
        public virtual string CreatedOn { get; set; }

        public virtual int? FileSize { get; set; }
        public virtual int? RId { get; set; }

        public virtual string Color { get; set; }

        public UserEditDto AssignedToFk { get; set; }
        public List<UserListDto> Assignees { get; set; }

        public List<UserEditDto> TodoAssignees { get; set; }

        public virtual bool IsArchieve { get; set; }

        public List<ChartDataDev> StatusCounts { get; set; }
        public virtual string Company { get; set; }
        public virtual string RICompany { get; set; }
        public virtual string RIDepartment { get; set; }
        public virtual string Department { get; set; }
        public virtual string StautusTypeName { get; set; }
        public virtual string PriorityTypeName { get; set; }
        public virtual string AsigneeToName { get; set; }
        public virtual string AssignedByTypeName { get; set; }
        public virtual string DateRange { get; set; }
        public virtual string AssignedByName { get; set; }
    }
}
