using System;
using Abp.Application.Services.Dto;

namespace GRC.KPIManagement.Dtos
{
    public class KPICategoryDto : EntityDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

    }
}