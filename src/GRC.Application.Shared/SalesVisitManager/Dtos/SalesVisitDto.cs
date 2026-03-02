using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesVisitDto : EntityDto
    {
        public DateTime? VisitDate { get; set; }

        public int? VisitType { get; set; }

        public int? Outcome { get; set; }

        public string Notes { get; set; }

        public long? UserId { get; set; }

        public int? SalesCompanyId { get; set; }

        public int? ParentId { get; set; }

        public string ActionsJson { get; set; }

        public string ServicesJson { get; set; }

        public bool CouldNotMeet { get; set; }

        public decimal? EstimatedValue { get; set; }

        public int? Currency { get; set; }

        public int? PipelineStatus { get; set; }

        public string ContactsJson { get; set; }

    }
}