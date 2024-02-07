using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class CreateOrEditTrainingRequiredDto : EntityDto<int?>
    {

        public string Title { get; set; }

        public string Description { get; set; }

        public long? UserId { get; set; }

    }
}