using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_CustomerLine
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_CompanyDivisionID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(30)]
        public string CustomerCode { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Openning Balance-Credit")]
        public decimal? OpenBalanceCredit { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Openning Balance-Debit")]
        public decimal? OpenBalanceDebit { get; set; }

        [DisplayName("Open-Balance")]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? OpenBalance { get; set; }



        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Current Balance-Credit")]
        public decimal? CurrentBalanceCredit { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Current Balance-Debit")]
        public decimal? CurrentBalanceDebit { get; set; }



        [DisplayName("Current-Balance")]
        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? CurrentBalance { get; set; }


        public int? LF_LoyaltyCardTypeID { get; set; }

       // [Index("LoyaltyCardNOIndex", IsUnique = true)]
        [StringLength(50)]
        public string LoyaltyCardNO { get; set; }

        [DefaultValue("0")]
        public decimal? LoyaltyCardPointsOpenBalance { get; set; }

        [DefaultValue("0")]
        public decimal? LoyaltyCardPointsCurrentBalance { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? LoyaltyCardIssueDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? LoyaltyCardExpiryDate { get; set; }



        [NotMapped]
        [ForeignKey("LF_LoyaltyCardTypeID")]
        public virtual LT_LoyaltyCardType LT_LoyaltyCardType { get; set; }

        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }
    }
}
