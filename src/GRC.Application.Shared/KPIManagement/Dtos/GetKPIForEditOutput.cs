using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class GetKPIForEditOutput
    {
        public CreateOrEditKPIDto KPI { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public bool HasEntries { get; set; }

    }
}