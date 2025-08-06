using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class CreateOrEditKPIEntryDto : EntityDto<int?>
    {

        public decimal DataValue { get; set; }

        public DateTime EntryDate { get; set; }

        public string Frequency { get; set; }

        public int? KPIId { get; set; }

    }

    public class ActualKPIEntryDto 
    {

        public decimal? DataValue { get; set; }
        public decimal? TargetValue { get; set; }
        public int? FinancialYearMonth { get; set; }
        public int? StartDayOfWeek { get; set; }
        public virtual string Frequency { get; set; }

        public string EntryDate { get; set; }

        public int? KPIId { get; set; }

    }

    public class TargetKPIEntryDto 
    {

        public decimal TargetValue { get; set; }
        public virtual string Frequency { get; set; }
        public int? FinancialYearMonth { get; set; }
        public int? StartDayOfWeek { get; set; }
        public string EntryDate { get; set; }

        public int? KPIId { get; set; }

    }

}