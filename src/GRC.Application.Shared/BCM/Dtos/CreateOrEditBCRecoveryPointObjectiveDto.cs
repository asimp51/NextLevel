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
        public List<BCSoftwareVendorLookupTableDto> Number { get; set; } = new List<BCSoftwareVendorLookupTableDto>();
        public CreateOrEditBCRecoveryPointObjectiveDto() { 
            for (int i = 0; i <= 100; i++) { 
                Number.Add(new BCSoftwareVendorLookupTableDto { DisplayName = i.ToString(), Id = i }); 
            } 
        }
    }
}