using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.MRM.Dtos
{
    public class TodoUserTaskStatusDto:EntityDto
    {
        public string FullName { get; set; }
        public long? AssigneeUserId { get; set; }
        public int? New { get; set; }
        public int? InProgress { get; set; }
        public int? OnHold { get; set; }
        public int? Completed { get; set; }
        public int? OverDue { get; set; }

    }
    public class TaskStatusRe
    {
        public int Id { get; set; }

        public string StatusName { get; set; }
    }
    public class TaskPriorityRe
    {
        public int Id { get; set; }

        public string PriorityName { get; set; }
    }
}
