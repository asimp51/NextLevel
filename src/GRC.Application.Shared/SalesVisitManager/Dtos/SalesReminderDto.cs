using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesReminderSummaryDto
    {
        public int Id { get; set; }
        public int ReminderType { get; set; }
        public DateTime ReminderDate { get; set; }
        public string Message { get; set; }
        public int Priority { get; set; }
        public int Status { get; set; }
    }

    public class SalesReminderDto : EntityDto
    {
        public int ReminderType { get; set; }

        public DateTime ReminderDate { get; set; }

        public string Message { get; set; }

        public int Status { get; set; }

        public int Priority { get; set; }

        public int? IsSingle { get; set; }

        public string Email { get; set; }

        public int? RecurrenceType { get; set; }

        public DateTime? RecurrenceEndDate { get; set; }

        public DateTime? SnoozedUntil { get; set; }

        public DateTime? CompletedDate { get; set; }

        public int SalesVisitId { get; set; }

        public int? SalesCompanyId { get; set; }

        public int? SalesWeeklyPlanId { get; set; }

        public long? UserId { get; set; }

        public int? SalesTeamId { get; set; }

        public long? CompletedByUserId { get; set; }

    }
}