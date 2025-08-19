using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class CreateOrEditSalesServiceDto : EntityDto<int?>
    {

        [Required]
        public string Name { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

    }
}