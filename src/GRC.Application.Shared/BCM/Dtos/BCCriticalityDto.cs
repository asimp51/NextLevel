using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCCriticalityDto : EntityDto
    {
        public int Priority { get; set; }

        public string Description { get; set; }

    }
}