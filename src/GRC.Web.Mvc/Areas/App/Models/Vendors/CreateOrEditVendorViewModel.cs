using GRC.BCM.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.Vendors
{
    public class CreateOrEditVendorModalViewModel
    {
        public CreateOrEditVendorDto Vendor { get; set; }

        public IEnumerable<Employee> VendorUserList { get; set; }

        public bool IsEditMode => Vendor.Id.HasValue;
    }
}