using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBCSoftwareForEditOutput
    {
        public CreateOrEditBCSoftwareDto BCSoftware { get; set; }

        public string VendorSupplierName { get; set; }

    }
}