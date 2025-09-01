using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCRevoveryStrategyDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }
        public int? Category { get; set; }

    }
}