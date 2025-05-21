using GRC.Authorization.Users.Dto;
using GRC.LookUps.Dtos;
using GRC.Organizations.Dto;
using System.Collections.Generic;

namespace GRC.TrainingManagement.Dtos
{
    public class GetTrainingForViewDto
    {
        public string SkillSet { get; set; }

        public TrainingDto Training { get; set; }
        public List<TrainingDto> Trainings { get; set; }

        public virtual int DesignationCount { get; set; }
        public virtual int DepartmentCount { get; set; }
        public virtual int UserTrainingCount { get; set; }
        public virtual int SkillSetCount { get; set; }
        public List<OrganizationUnitDto> OrganizationUnitList { get; set; }
        public List<LTDesignationDto> DesignationList { get; set; }
        public string OrganizationUnits { get; set; }
        public string Designations { get; set; }

        public string Users { get; set; }

        public List<TrainingDto> TrainingList { get; set; }

        public List<UserEditDto> UserList { get; set; }

        public virtual int TrainingCount { get; set; }

        public virtual int PersonnelCount { get; set; }
    }
}