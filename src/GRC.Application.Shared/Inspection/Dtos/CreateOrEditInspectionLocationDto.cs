using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditInspectionLocationDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

    }
}