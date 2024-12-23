using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCMSTermDto : EntityDto<int?>
    {

        [Required]
        public string Term { get; set; }

        public string Abbreviation { get; set; }

        public string Explanation { get; set; }

    }
}