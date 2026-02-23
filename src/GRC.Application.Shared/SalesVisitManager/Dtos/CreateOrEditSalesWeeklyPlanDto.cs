using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class CreateOrEditSalesWeeklyPlanDto : EntityDto<int?>
    {

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int? DailyVisitTarget { get; set; }

        public int? NewVisitRatio { get; set; }

        public bool OptimizeRoute { get; set; }

        public int? Status { get; set; }

        public string PlanName { get; set; }

        public string Notes { get; set; }

        public string FilterContext { get; set; }

        public long? UserId { get; set; }

        public int? SalesTeamId { get; set; }

    }
}