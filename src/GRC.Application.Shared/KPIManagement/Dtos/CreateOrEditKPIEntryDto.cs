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
}