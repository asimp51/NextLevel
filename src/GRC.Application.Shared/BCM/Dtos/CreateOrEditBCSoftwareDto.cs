using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCSoftwareDto : EntityDto<int?>
    {

        [Required]
        public string ApplicationName { get; set; }

        public int? IsCritical { get; set; }

        public int? VendorId { get; set; }

    }
}