using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.Auditing;
using Abp.MultiTenancy;
using GRC.RiskManagement.Dtos;

namespace GRC.MultiTenancy.Dto
{
    public class TenantEditDto : EntityDto
    {
        public const int MaxDescriptionLength = 64 * 1024; //64KB

        [Required]
        [StringLength(AbpTenantBase.MaxTenancyNameLength)]
        public string TenancyName { get; set; }

        [Required]
        [StringLength(TenantConsts.MaxNameLength)]
        public string Name { get; set; }

        public virtual int? SectorId { get; set; }

        public List<RiskHazardRiskTypeLookupTableDto> SectorList { get; set; }

        [DisableAuditing]
        public string ConnectionString { get; set; }

        public int? EditionId { get; set; }

        public bool IsActive { get; set; }

        public DateTime? SubscriptionEndDateUtc { get; set; }

        public bool IsInTrialPeriod { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Vision { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Mission { get; set; }
        [MaxLength(MaxDescriptionLength)]
        public virtual string Values { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string QualityPolicy { get; set; }

    }


    public class TenantEditStrategyDto : EntityDto
    {
        public const int MaxDescriptionLength = 64 * 1024; //64KB

         [MaxLength(MaxDescriptionLength)]
        public virtual string Vision { get; set; }

        [MaxLength(MaxDescriptionLength)]
        public virtual string Mission { get; set; }
        [MaxLength(MaxDescriptionLength)]
        public virtual string Values { get; set; }

      

    }

}