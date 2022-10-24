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
        public List<TaskStatusDto> ProjectStatus { get; set; }
        public List<long> UserAccess { get; set; }
   
        public string UserName { get; set; }
        public string PriorityName { get; set; }

        public string StatusName { get; set; }
        public List<UserListDto> Assignees { get; set; }

    }
}