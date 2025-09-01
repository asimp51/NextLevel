using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Abp.Collections.Extensions;
using Abp.Extensions;
using Abp.MultiTenancy;
using Abp.Timing;
using GRC.Authorization.Users;

using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.Common;
using GRC.Editions;
using GRC.MRM;
using GRC.MultiTenancy.Payments;
using Abp.Application.Services.Dto;

namespace GRC.MultiTenancy.Dto
{
    public class TenantDto1 :AuditedEntity<int>
    {
        
            public const int MaxLogoMimeTypeLength = 64;
            public const int MaxDescriptionLength = 64 * 1024; //64KB

        //Can add application specific tenant properties here
            public int? FinancialYearMonth { get; set; }
            public int? StartDayOfWeek { get; set; }
        public string Name { get; set; }
        public virtual int? FileStorageProvider { get; set; }
            public virtual decimal? FileStorageSpace { get; set; }
            public virtual int? Currency { get; set; }

            public virtual int? SectorId { get; set; }
            public virtual int? ParentId { get; set; }
            public virtual bool IsCompany { get; set; }

            public virtual string ClientKeyId { get; set; }
            public virtual string ClientKeySecret { get; set; }

            [MaxLength(MaxDescriptionLength)]
            public virtual string Vision { get; set; }

            [MaxLength(MaxDescriptionLength)]
            public virtual string Mission { get; set; }
            [MaxLength(MaxDescriptionLength)]
            public virtual string Values { get; set; }

            [MaxLength(MaxDescriptionLength)]
            public virtual string QualityPolicy { get; set; }

            [MaxLength(MaxDescriptionLength)]
            public virtual string Question { get; set; }

            [MaxLength(MaxDescriptionLength)]
            public virtual string Answer { get; set; }

            public virtual string BusinessPlanFilePath { get; set; }


            public DateTime? SubscriptionEndDateUtc { get; set; }

            public bool IsInTrialPeriod { get; set; }

            public virtual Guid? CustomCssId { get; set; }

            public virtual Guid? LogoId { get; set; }

            [MaxLength(MaxLogoMimeTypeLength)]
            public virtual string LogoFileType { get; set; }

            public SubscriptionPaymentType SubscriptionPaymentType { get; set; }

    }
}
