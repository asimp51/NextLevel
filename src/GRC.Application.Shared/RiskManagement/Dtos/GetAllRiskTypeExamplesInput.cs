using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskTypeExamplesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string ExampleFilter { get; set; }

        public string RiskTypeTitleFilter { get; set; }

    }
}