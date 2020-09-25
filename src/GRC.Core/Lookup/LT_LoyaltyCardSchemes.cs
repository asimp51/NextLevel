using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_LoyaltyCardSchemes : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int LF_LoyaltyCardTypeID { get; set; }

        [DisplayName("Activation Date From")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ActiveDateFrom { get; set; }

        [DisplayName("Activation Date Till")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ActiveDateTo { get; set; }

        [DefaultValue("0")]
        public decimal PurchasesFrom { get; set; }

        [DefaultValue("0")]
        public decimal PurchasesTo { get; set; }

        [DefaultValue("0")]
        public short? PointsFactor { get; set; }

        [DefaultValue("0")]
        public decimal? EarnedPoints { get; set; }

        [DefaultValue("0")]
        public int? PointsValidityPeriod { get; set; }

        [DisplayName("Points Expire date")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? PointsExpiryDate { get; set; }

        [NotMapped]
        [ForeignKey("LF_LoyaltyCardTypeID")]
        public virtual LT_LoyaltyCardType LT_LoyaltyCardType { get; set; }
    }
}
