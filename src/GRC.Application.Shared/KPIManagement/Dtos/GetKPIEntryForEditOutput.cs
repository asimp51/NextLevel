using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class GetKPIEntryForEditOutput
    {
        public CreateOrEditKPIEntryDto KPIEntry { get; set; }

        public string KPIKPIName { get; set; }

    }
}