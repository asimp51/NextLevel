using GRC.Authorization.Users.Dto;
using GRC.Organizations.Dto;
using GRC.TrainingManagement.Dtos;
using System.Collections.Generic;

namespace GRC.LookUps.Dtos
{
    public class GetLTDesignationForViewDto
    {
		public LTDesignationDto LTDesignation { get; set; }
        public List<SkillSetRoleDto> SkillSetRoles { get; set; }
        public string Trainings { get; set; }
        public string Users { get; set; }

        public int? PersonnelCount { get; set; }
        public List<UserEditDto> UserList { get; set; }
        public List<TrainingDto> TrainingList { get; set; }

        public int? TrainingCount { get; set;}

    }

    public class GetDepartmentForViewDto
    {
        public OrganizationUnitDto Department { get; set; }

        public List<SkillSetRoleDto> SkillSetRoles { get; set; }
        public string Trainings { get; set; }
        public string Users { get; set; }
        public List<UserEditDto> UserList { get; set; }
        public List<TrainingDto> TrainingList { get; set; }
        public int? PersonnelCount { get; set; }
        public int? TrainingCount { get; set; }
    }
}