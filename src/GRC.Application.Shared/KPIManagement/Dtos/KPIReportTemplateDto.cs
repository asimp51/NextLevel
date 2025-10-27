using System;
using Abp.Application.Services.Dto;

namespace GRC.KPIManagement.Dtos
{
    public class KPIReportTemplateDto : EntityDto
    {
        public string Name { get; set; }

        public string ConfigJson { get; set; }

        public bool IsShared { get; set; }

        public long? UserId { get; set; }

    }
}