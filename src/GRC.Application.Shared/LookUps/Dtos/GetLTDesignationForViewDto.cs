using GRC.Organizations.Dto;
using GRC.TrainingManagement.Dtos;
using System.Collections.Generic;

namespace GRC.LookUps.Dtos
{
    public class GetLTDesignationForViewDto
    {
		public LTDesignationDto LTDesignation { get; set; }
        public List<SkillSetRoleDto> SkillSetRoles { get; set; }

        public int? PersonnelCount { get; set; }
        public int? TrainingCount { get; set;}

    }

    public class GetDepartmentForViewDto
    {
        public OrganizationUnitDto Department { get; set; }

        public List<SkillSetRoleDto> SkillSetRoles { get; set; }

        public int? PersonnelCount { get; set; }
        public int? TrainingCount { get; set; }
    }
}