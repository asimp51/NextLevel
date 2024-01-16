using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class CreateOrEditSkillSetDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }

        public int Target { get; set; }

        public int TrainTo { get; set; }

    }
}