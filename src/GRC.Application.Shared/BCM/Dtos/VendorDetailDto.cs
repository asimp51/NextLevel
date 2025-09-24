using System;

namespace GRC.BCM.Dtos
{
    public class VendorDetailDto
    {
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string Address { get; set; }
        public string Services { get; set; }
        public DateTime? CreatedDate { get; set; }
        public VendorContactDto PrimaryContact { get; set; }
        public VendorContactDto SecondaryContact { get; set; }

        public VendorDetailDto()
        {
            PrimaryContact = new VendorContactDto();
            SecondaryContact = new VendorContactDto();
        }
    }

    public class VendorContactDto
    {
        public string ContactPersonName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Resource { get; set; }
        public bool IsPrimary { get; set; }
    }
}