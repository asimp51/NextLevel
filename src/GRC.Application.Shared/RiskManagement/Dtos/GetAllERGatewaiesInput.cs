using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllERGatewaiesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string CategoryFilter { get; set; }

        public string JsonQuestionsFilter { get; set; }

        public int? IsPublishFilter { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}