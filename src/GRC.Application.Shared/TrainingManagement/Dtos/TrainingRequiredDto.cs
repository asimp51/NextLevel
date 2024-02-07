using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class TrainingRequiredDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public long? UserId { get; set; }

    }
}