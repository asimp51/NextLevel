using Abp.Application.Services.Dto;
using System;

namespace GRC.TrainingManagement.Dtos
{
    public class GetAllSkillSetRolesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string SkillSetTitleFilter { get; set; }
        public int? skillset { get; set; }

        public string RoleNameFilter { get; set; }

        public string LTDesignationDesignationTitleFilter { get; set; }
        
        public string UserNameFilter { get; set; }

    }
}