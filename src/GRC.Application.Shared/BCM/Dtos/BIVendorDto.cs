using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BIVendorDto : EntityDto
    {
        public string NondeliveryConsequences { get; set; }

        public int? SLA { get; set; }

        public int? BIProcessId { get; set; }

        public int? VendorId { get; set; }

        public int? BackUpVendorId { get; set; }

    }
}