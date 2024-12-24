using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.Inspection.Dtos;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCRecoveryPointObjectiveDto : EntityDto<int?>
    {

        public string Title { get; set; }

        public string Description { get; set; }

        public int? RPONumber { get; set; }

        public int? RPOSign { get; set; }

        public int? RPORange { get; set; }
        public List<BCSoftwareVendorLookupTableDto> Number = new List<BCSoftwareVendorLookupTableDto>
{
    new BCSoftwareVendorLookupTableDto{ DisplayName = "0", Id=1 },

    new BCSoftwareVendorLookupTableDto{ DisplayName = "1", Id=2 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "2", Id=3 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "3 ", Id=4 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "4", Id=5},
    new BCSoftwareVendorLookupTableDto{ DisplayName = "5", Id=6 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "6", Id=7 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "7", Id=8 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "8", Id=9 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "9", Id=10 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "10", Id= 11},

};
        public List<BCSoftwareVendorLookupTableDto> Range = new List<BCSoftwareVendorLookupTableDto>
{
    new BCSoftwareVendorLookupTableDto{ DisplayName = "Seconds", Id=1 },

    new BCSoftwareVendorLookupTableDto{ DisplayName = "Minutes", Id=2 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "Hours", Id=3 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "Days ", Id=4 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "Weeks", Id=5},
    new BCSoftwareVendorLookupTableDto{ DisplayName = "Months", Id=6 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "Years", Id=7 },
   

};
        public List<BCSoftwareVendorLookupTableDto> Sign = new List<BCSoftwareVendorLookupTableDto>
{
    new BCSoftwareVendorLookupTableDto{ DisplayName = ">", Id=1 },

    new BCSoftwareVendorLookupTableDto{ DisplayName = "<", Id=2 },
    new BCSoftwareVendorLookupTableDto{ DisplayName = "=", Id=3 },
    

};
    }
}