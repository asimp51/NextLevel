using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCCriticalityDto : EntityDto
    {
        public int Priority { get; set; }

        public string Description { get; set; }

        public bool Prioritize { get; set; }

    }

    public class UpdatePrioritizeDto
    {
        public int Id { get; set; }
        public bool Prioritize { get; set; }
    }

    public class SwapPrioritiesDto
    {
        public int Id1 { get; set; }
        public int Priority1 { get; set; }
        public int Id2 { get; set; }
        public int Priority2 { get; set; }
    }
}