using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class CreateOrEditTrainingDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }
        public virtual string TrainingProvider { get; set; }
        public virtual int? ExpiryNo { get; set; }
        public virtual int? ExpiryFrequency { get; set; }

    }
}