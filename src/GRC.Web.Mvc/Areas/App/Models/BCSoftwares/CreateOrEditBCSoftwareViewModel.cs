using GRC.BCM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCSoftwares
{
    public class CreateOrEditBCSoftwareModalViewModel
    {
        public CreateOrEditBCSoftwareDto BCSoftware { get; set; }

        public string VendorSupplierName { get; set; }

        public List<BCSoftwareVendorLookupTableDto> BCSoftwareVendorList { get; set; }

        public bool IsEditMode => BCSoftware.Id.HasValue;
    }
}