using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllLocationsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string AddressFilter { get; set; }

    }
}