using Abp.Application.Services.Dto;
using System;

namespace GRC.KPIManagement.Dtos
{
    public class GetAllKPIFormulaDependenciesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string KPIKPINameFilter { get; set; }

        public string KPIKPIName2Filter { get; set; }

    }
}