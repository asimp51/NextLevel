using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBIVendorForEditOutput
    {
        public CreateOrEditBIVendorDto BIVendor { get; set; }

        public string BIProcessTitle { get; set; }

        public string VendorSupplierName { get; set; }

        public string VendorSupplierName2 { get; set; }

    }
}