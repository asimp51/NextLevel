using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class CreateOrEditSalesTargetDto : EntityDto<int?>
    {

        public DateTime? To { get; set; }

        public DateTime? From { get; set; }

        public DateTime? Period { get; set; }

        public int? TargetType { get; set; }

        public int? VisitTarget { get; set; }

        public int? LeadTarget { get; set; }

        public decimal? RevenueTarget { get; set; }

        public int? VisitAchieved { get; set; }

        public int? LeadAchieved { get; set; }

        public decimal? RevenueAchieved { get; set; }

        public int? Status { get; set; }

        public string Notes { get; set; }

        public long UserId { get; set; }

        public int? SalesTeamId { get; set; }

    }
}