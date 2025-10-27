using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class CreateOrEditKPIReportTemplateDto : EntityDto<int?>
    {

        public string Name { get; set; }

        public string ConfigJson { get; set; }

        public bool IsShared { get; set; }

        public long? UserId { get; set; }

    }
}