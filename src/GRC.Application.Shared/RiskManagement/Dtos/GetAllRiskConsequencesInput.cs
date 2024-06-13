using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskConsequencesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string ConsequenceFilter { get; set; }

        public string RiskHazardDescriptionFilter { get; set; }

    }
}