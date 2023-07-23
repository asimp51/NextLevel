using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class GetKPICategoryForEditOutput
    {
        public CreateOrEditKPICategoryDto KPICategory { get; set; }

    }
}