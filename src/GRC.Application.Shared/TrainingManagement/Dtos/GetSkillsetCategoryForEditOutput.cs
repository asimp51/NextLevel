using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class GetSkillsetCategoryForEditOutput
    {
        public CreateOrEditSkillsetCategoryDto SkillsetCategory { get; set; }

    }
}