using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class GetKPIReportTemplateForEditOutput
    {
        public CreateOrEditKPIReportTemplateDto KPIReportTemplate { get; set; }

        public string UserName { get; set; }

    }
}