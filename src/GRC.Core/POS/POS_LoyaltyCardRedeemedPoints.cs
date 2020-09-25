using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.POS
{
    public partial class POS_LoyaltyCardRedeemedPoints : BaseEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key]
        [StringLength(30)]
        public string SalesRefNO { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ? TransactionDate { get; set; }

        public int LF_CompanyDivisionID { get; set; }

        [Required]
        [StringLength(30)]
        public string CustomerCode { get; set; }

        public int ? LF_LoyaltyCardTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string LoyaltyCardNO { get; set; }

        [DefaultValue("0")]
        public decimal ? InvoiceAmnt { get; set; }

        [DefaultValue("0")]
        public short ? RedeemedPoints { get; set; }

        [DefaultValue("0")]
        public decimal? RedeemedPointsValue { get; set; }


        [NotMapped]
        [ForeignKey("LF_LoyaltyCardTypeID")]
        public virtual LT_LoyaltyCardType LT_LoyaltyCardType { get; set; }

        [NotMapped]
        [ForeignKey("SalesRefNO")]
        public virtual POS_SalesHeader POS_SalesHeader { get; set; }
    }
}
