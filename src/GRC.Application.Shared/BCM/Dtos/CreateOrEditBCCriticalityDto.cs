using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCCriticalityDto : EntityDto<int?>
    {

        public int Priority { get; set; }

        [Required]
        public string Description { get; set; }
        public virtual int? RTONumber { get; set; }

        public virtual int? RTOSign { get; set; }

        public virtual int? RRORange { get; set; }

        public virtual int? MTPDNumber { get; set; }

        public virtual int? MTPDSign { get; set; }

        public virtual int? MTPDRange { get; set; }

        public bool Prioritize { get; set; }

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
        public CreateOrEditBCCriticalityDto()
        {
            for (int i = 0; i <= 100; i++)
            {
                Number.Add(new BCSoftwareVendorLookupTableDto { DisplayName = i.ToString(), Id = i });
            }
        }
    }

    public class UpdateBCCriticalityDto : EntityDto<int?>
    {

        public virtual string DivId { get; set; }

        public virtual int? Number { get; set; }

        public virtual int? Sign { get; set; }

        public virtual int? Range { get; set; }


       
    }
}