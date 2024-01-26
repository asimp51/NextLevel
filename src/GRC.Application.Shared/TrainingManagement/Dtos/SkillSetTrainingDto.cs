using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetTrainingDto : EntityDto
    {
        public int? IsRequired { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public int? SkillSetId { get; set; }

        public int? TrainingId { get; set; }

    }
}