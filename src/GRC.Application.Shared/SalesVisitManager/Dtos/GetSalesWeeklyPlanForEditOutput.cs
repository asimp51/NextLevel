using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesWeeklyPlanForEditOutput
    {
        public CreateOrEditSalesWeeklyPlanDto SalesWeeklyPlan { get; set; }

        public string UserName { get; set; }

    }
}