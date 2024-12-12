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
    public class TodoDataSource
    {
        public TodolistDto Todolist { get; set; }
        public List<long?> UserIds { get; set; }
        public List<UserListDto> Assignees { get; set; }
        public int SubTaskCount { get; set; }
        public int FileAttachedCount { get; set; }
        public int CommentCount { get; set; }
        public string UserName { get; set; }
    }
}
