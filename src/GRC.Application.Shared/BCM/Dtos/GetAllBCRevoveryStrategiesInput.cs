using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCRevoveryStrategiesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

    }
}