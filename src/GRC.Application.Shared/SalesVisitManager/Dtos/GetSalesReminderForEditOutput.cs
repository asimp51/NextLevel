using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesReminderForEditOutput
    {
        public CreateOrEditSalesReminderDto SalesReminder { get; set; }

        public string SalesVisitNotes { get; set; }

        public string SalesCompanyName { get; set; }

        public string SalesWeeklyPlanPlanName { get; set; }

        public string UserName { get; set; }

        public string SalesTeamName { get; set; }

        public string UserName2 { get; set; }

    }
}