using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetSalesWeeklyPlanItemForEditOutput
    {
        public CreateOrEditSalesWeeklyPlanItemDto SalesWeeklyPlanItem { get; set; }

        public string SalesVisitNotes { get; set; }

        public string SalesWeeklyPlanNotes { get; set; }

        public string SalesCompanyName { get; set; }

    }
}