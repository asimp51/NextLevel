using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCSoftwareDto : EntityDto
    {
        public string ApplicationName { get; set; }

        public int? IsCritical { get; set; }

        public int? VendorId { get; set; }

    }
}