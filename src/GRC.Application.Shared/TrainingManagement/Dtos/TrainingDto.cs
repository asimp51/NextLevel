using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class TrainingDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

    }
}