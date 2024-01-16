using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetDto : EntityDto
    {
        public string Title { get; set; }

        public int Target { get; set; }

        public int TrainTo { get; set; }

    }
}