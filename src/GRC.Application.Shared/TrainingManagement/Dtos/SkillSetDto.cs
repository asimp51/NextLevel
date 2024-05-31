using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetDto : FullAuditedEntityDto
    {
        public string Title { get; set; }
		
	public int ResultId { get; set; }

		public int? Target { get; set; }
        public  int? CompetencyMatrixId { get; set; }
        public int? ManagerAssessmentId { get; set; }

        
        public int? TrainTo { get; set; }
        public string CategoryName { get; set; }
        public string CreatorName { get; set; }
        public string ModifierName { get; set; }
		public  long? UserId { get; set; }
        public int UserSkillSetCount { get; set; }

        public int TrainingCount { get; set; }
        public int DesignationCount { get; set; }
        public int DepartmentCount { get; set; }

        public int PersonnelCount { get; set; }

    }
}