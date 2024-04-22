using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditDashboardDto : EntityDto<int?>
    {

        [Required]
        public string Name { get; set; }

    }
}