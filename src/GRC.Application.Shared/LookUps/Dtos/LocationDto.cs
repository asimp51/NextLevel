using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class LocationDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

    }
}