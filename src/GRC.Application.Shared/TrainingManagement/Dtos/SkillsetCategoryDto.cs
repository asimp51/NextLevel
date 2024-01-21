using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillsetCategoryDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

    }
}