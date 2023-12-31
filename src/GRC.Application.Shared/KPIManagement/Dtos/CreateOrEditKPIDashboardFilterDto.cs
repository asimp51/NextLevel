using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class CreateOrEditKPIDashboardFilterDto : EntityDto<int?>
    {
        public virtual string DashboardGuid { get; set; }
        public virtual string Name { get; set; }

        public DateTime? FirstStartDate { get; set; }

        public DateTime? SecondStartDate { get; set; }

        public DateTime? FirstEndDate { get; set; }

        public DateTime? SecondEndDate { get; set; }

        public string FirstStartDateS { get; set; }

        public string SecondStartDateS { get; set; }

        public string FirstEndDateS { get; set; }

        public string SecondEndDateS { get; set; }

        public string UserList { get; set; }

        public string ChartType { get; set; }

        public int? Frequency { get; set; }

        public int? FirstKPIId { get; set; }

        public int? SecondKPIId { get; set; }

        public bool ShowTarget { get; set; }

        public bool ShowAverage { get; set; }

        public bool ShowValue { get; set; }

        public bool ShowCumulative { get; set; }

        public bool Invert { get; set; }

    }
}