using Abp.Application.Services.Dto;
using System;

namespace GRC.Common.Dtos
{
    public class GetAllKPIRisksInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string KPIKPINameFilter { get; set; }

        public string RiskTitleFilter { get; set; }

    }
}