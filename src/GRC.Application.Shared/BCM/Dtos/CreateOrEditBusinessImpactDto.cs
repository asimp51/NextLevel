using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.RiskManagement.Dtos;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBusinessImpactDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }
        public int? TenantId { get; set; }

        public DateTime? NextReviewDate { get; set; }

        public string Methodology { get; set; }

        public string Purpose { get; set; }

        public string Steps { get; set; }

        public string OrganizationUnits { get; set; }
     //   public List<BIDepartmentDto> Departments { get; set; }

        public virtual string Teams { get; set; }

        public virtual string DynamicJson { get; set; }

    }
}