using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditERMAssessmentDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }

        public string Team { get; set; }

        public int? Immature { get; set; }

        public int? Optimised { get; set; }

        public int? Managed { get; set; }

        public int? Performed { get; set; }

        public int? Aware { get; set; }

        public string Notes { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}