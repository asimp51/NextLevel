using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class CreateOrEditSkillSetTrainingDto : EntityDto<int?>
    {

        public bool IsRequired { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public int? SkillSetId { get; set; }

        public int? TrainingId { get; set; }

    }
}