using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCRevoveryStrategyDto : EntityDto<int?>
    {

        public int? Category { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

    }
}