using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;
using System.Collections.Generic;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectForViewDto
    {
		public ProjectDto Project { get; set; }
        public List<ProjectDto> Projects { get; set; }
        public int SubTaskCount { get; set; }
        public int FileAttachedCount { get; set; }
        public int CommentCount { get; set; }
        public List<ProjectFileDto> ProjectFiles { get; set; }
        public List<TaskStatusDto> ProjectStatus { get; set; }
        public List<long> UserAccess { get; set; }
   
        public string FullName { get; set; }
        public string PriorityName { get; set; }

        public string StatusName { get; set; }
        public List<UserListDto> Assignees { get; set; }

    }
}