using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BusinessImpactDto : EntityDto
    {
        public string Title { get; set; }

        public DateTime? NextReviewDate { get; set; }

        public string Methodology { get; set; }

        public string Purpose { get; set; }

        public string Steps { get; set; }

        public string OrganizationUnits { get; set; }

        public string Teams { get; set; }

        public string DynamicJson { get; set; }

    }
}