using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BIDepartmentDto : EntityDto
    {
        public string Department { get; set; }

        public int BusinessImpactId { get; set; }

    }
}