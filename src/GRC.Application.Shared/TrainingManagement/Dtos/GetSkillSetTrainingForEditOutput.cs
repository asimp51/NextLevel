using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class GetSkillSetTrainingForEditOutput
    {
        public CreateOrEditSkillSetTrainingDto SkillSetTraining { get; set; }

        public string SkillSetTitle { get; set; }

        public string TrainingTitle { get; set; }

    }
}