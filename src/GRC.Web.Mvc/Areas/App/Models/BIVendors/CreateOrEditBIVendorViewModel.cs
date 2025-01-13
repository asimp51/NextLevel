using GRC.BCM.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BIVendors
{
    public class CreateOrEditBIVendorModalViewModel
    {
        public CreateOrEditBIVendorDto BIVendor { get; set; }

        public string BIProcessTitle { get; set; }

        public string VendorSupplierName { get; set; }

        public string VendorSupplierName2 { get; set; }

        public List<BIVendorBIProcessLookupTableDto> BIVendorBIProcessList { get; set; }

        public List<BIVendorVendorLookupTableDto> BIVendorVendorList { get; set; }

        public bool IsEditMode => BIVendor.Id.HasValue;
    }
}