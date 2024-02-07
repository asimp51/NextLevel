using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetResultDto : EntityDto
    {
        public string SelfNotes { get; set; }

        public string ManagerNotes { get; set; }

        public int? SelfAssessmentId { get; set; }

        public int? ManagerAssessmentId { get; set; }

    }
}