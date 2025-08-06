using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class GetKPIFormulaDependencyForEditOutput
    {
        public CreateOrEditKPIFormulaDependencyDto KPIFormulaDependency { get; set; }

        public string KPIKPIName { get; set; }

        public string KPIKPIName2 { get; set; }

    }
}