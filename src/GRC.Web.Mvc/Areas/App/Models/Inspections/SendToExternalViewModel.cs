using GRC.Inpection.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Inspections
{
    public class SendToExternalViewModel
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public List<VendorLookupDto> Vendors { get; set; } = new List<VendorLookupDto>();
    }
}
