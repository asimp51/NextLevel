using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class CreateOrEditKPICategoryDto : EntityDto<int?>
    {

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

    }
}