using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Vendors
{
    public class CreateOrEditVendorModalViewModel
    {
        public CreateOrEditVendorDto Vendor { get; set; }

        public bool IsEditMode => Vendor.Id.HasValue;
    }
}