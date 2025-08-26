using System;
using Abp.Application.Services.Dto;

namespace GRC.BCN.Dtos
{
    public class DifficultyTypeDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

    }
}