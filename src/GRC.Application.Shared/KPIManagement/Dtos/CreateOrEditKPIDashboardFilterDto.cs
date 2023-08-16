using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class CreateOrEditKPIDashboardFilterDto : EntityDto<int?>
    {

        public DateTime? FirstStartDate { get; set; }

        public DateTime? SecondStartDate { get; set; }

        public DateTime? FirstEndDate { get; set; }

        public DateTime? SecondEndDate { get; set; }

        public string UserList { get; set; }

        public int? ChartType { get; set; }

        public int? Frequency { get; set; }

        public int? FirstKPIId { get; set; }

        public int? SecondKPIId { get; set; }

        public bool ShowTarget { get; set; }

        public bool ShowAverage { get; set; }

        public bool ShowValue { get; set; }

        public string ShowComulative { get; set; }

        public bool Invert { get; set; }

    }
}