using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCDependencyDto : EntityDto<int?>
    {

        [Required]
        public string DependencyType { get; set; }

        public string Description { get; set; }

    }
}