using System;
using Abp.Application.Services.Dto;

namespace GRC.Common.Dtos
{
    public class SectorDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

    }
}