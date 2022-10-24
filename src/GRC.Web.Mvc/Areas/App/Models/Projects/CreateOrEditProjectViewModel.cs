using GRC.WorkManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.Authorization.Users.Dto;

namespace GRC.Web.Areas.App.Models.Projects
{
    public class CreateOrEditProjectModalViewModel
    {
       public CreateOrEditProjectDto Project { get; set; }

        public List<dynamic> ProjectUserList { get; set; }

        public long[] SelectedAssigneesId { get; set; }
        public List<UserListDto> Assignees { get; set; }

        public bool IsEditMode => Project.Id.HasValue;
    }
}