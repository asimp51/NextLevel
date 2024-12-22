using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCCriticalityDto : EntityDto<int?>
    {

        public int Priority { get; set; }

        [Required]
        public string Description { get; set; }

    }
}