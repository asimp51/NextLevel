using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models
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
