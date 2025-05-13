using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using GRC.DocumentControl.Dtos;
using GRC.LookUps.Dtos;
using GRC.Organizations.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetDto : FullAuditedEntityDto
    {
        public string Title { get; set; }

        public int ResultId { get; set; }

		public int? Target { get; set; }
        public  int? CompetencyMatrixId { get; set; }
        public int? ManagerAssessmentId { get; set; }

		public virtual DateTime? NextAssessmentDate { get; set; }
        public string CategoryName { get; set; }

        public virtual DateTime? SelfValidateDate { get; set; }
		public virtual DateTime? ManagerValidateDate { get; set; }
		public virtual int? ParentId { get; set; }

		public virtual string SelfNotes { get; set; }

		public virtual string ManagerNotes { get; set; }

		public virtual int? SelfAssessmentId { get; set; }
		public int? TrainTo { get; set; }
        public string CreatorName { get; set; }
        public string ModifierName { get; set; }
		public  long? UserId { get; set; }
        public int UserSkillSetCount { get; set; }

        public int TrainingCount { get; set; }
        public int DesignationCount { get; set; }
        public int DepartmentCount { get; set; }

        public int PersonnelCount { get; set; }

        public List<SkillSetRoleDto> SkillSetRoleList { get; set; }
        public List<SkillSetResultDto> SkillSetResults { get; set; }
        public List<SkillSetTrainingDto> SkillSetTrainings { get; set; }

        
        public string OrganizationUnits { get; set; }
        public string Designations { get; set; }

        public string Trainings { get; set; }
        public string Users { get; set; }


        public List<OrganizationUnitDto> OrganizationUnitList { get; set; }
        public List<LTDesignationDto> DesignationList { get; set; }


        public List<TrainingDto> TrainingList { get; set; }

        public List<UserEditDto> UserList { get; set; }

    }
}