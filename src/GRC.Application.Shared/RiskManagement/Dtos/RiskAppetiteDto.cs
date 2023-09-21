using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskAppetiteDto : AuditedEntityDto
    {
        public int? AppetiteId { get; set; }
        public int? AppetiteScore { get; set; }
        public string AppetiteDescription { get; set; }

        public string Description { get; set; }

        public string Qualitative { get; set; }

        public string Quantitative { get; set; }

        public string Custom { get; set; }

        public int? SelectedId { get; set; }
        public  DateTime? ActivationDate { get; set; }
        public  bool IsActive { get; set; }

        public  DateTime? PublishDate { get; set; }
        public  bool IsPublish { get; set; }

        public decimal? SliderValue { get; set; }

        public int? RiskTypeId { get; set; }
        public DateTime? LastModificationTime { get; set; }

        //
        // Summary:
        //     Last modifier user of this entity.
        public long? LastModifierUserId { get; set; }

    }
}