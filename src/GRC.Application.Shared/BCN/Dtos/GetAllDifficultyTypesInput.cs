using Abp.Application.Services.Dto;
using System;

namespace GRC.BCN.Dtos
{
    public class GetAllDifficultyTypesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

    }
}