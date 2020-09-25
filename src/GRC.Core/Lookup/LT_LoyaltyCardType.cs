using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_LoyaltyCardType : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string LoyaltyCardEn { get; set; }

        [StringLength(50)]
        public string LoyaltyCardAr { get; set; }

        [DefaultValue("0")]
        public decimal? HotPoint { get; set; }

        [DefaultValue("0")]
        public short? ValidityPeriod { get; set; }

        
    }
}
