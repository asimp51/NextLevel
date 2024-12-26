using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBusinessImpactDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }

        public DateTime? NextReviewDate { get; set; }

        public string Methodology { get; set; }

        public string Purpose { get; set; }

        public string Steps { get; set; }

        public string OrganizationUnits { get; set; }

    }
}