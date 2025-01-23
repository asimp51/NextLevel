using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.MRM.Dtos;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GRC.TrainingManagement.Dtos
{
    public class CreateOrEditSkillSetDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }

        public int Target { get; set; }

        public int TrainTo { get; set; }

        public virtual int CompetencyMatrixId { get; set; }


        public virtual int? SkillsetCategoryId { get; set; }
        public List<SkillSetTrainingDto> SkillsetTraining { get; set; }
        public List<string> Role { get; set; }
        public List<long?> User { get; set; }
        public virtual string SkillSetOrganizationUnitIds { get; set; }
        public virtual List<long?> SkillSetOrganizationUnitId { get; set; }




    }
}