using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.POS
{
    public partial class POS_SalesHeader : BaseEntity
    {
        
        [Key]
        [StringLength(30)]
        public string RefSaleNO { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

       
        public int LF_CompanyDivisionID { get; set; }


        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ? TransactionDate { get; set; }

        [StringLength(30)]
        public string CustomerCode { get; set; }

        [DefaultValue("0")]
        public decimal AdditionalDiscountAmnt { get; set; }
        [DefaultValue("0")]
        public decimal totInvoiceAmnt { get; set; }
        [DefaultValue("0")]
        public decimal? totInvoiceCost { get; set; }

        //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [DefaultValue("0")]
        public decimal totPaidAmnt { get; set; }

        [StringLength(30)]
        public string CreditNoteNO { get; set; }

        [StringLength(50)]
        public string SalesPerson { get; set; }

        [StringLength(50)]
        public string CreditCardNO { get; set; }

       
        public int? LF_CreditCardTypeID { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? CreditCardExpiryDate { get; set; }

        [StringLength(100)]
        public string ChequeOrBankTransfer_NO { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ChequeOrBankTransfer_Date { get; set; }

        [StringLength(100)]
        [Display(Name = "Cheque Bank Name")]
        public string ChequeBankName { get; set; }

        [StringLength(100)]
        public string BankName { get; set; }

        [StringLength(100)]
        public string BankAddress { get; set; }

        [StringLength(100)]
        public string BankBranch { get; set; }

        [StringLength(100)]
        public string BankAccountNO { get; set; }

        [StringLength(100)]
        public string BankAccountHolder { get; set; }

        [StringLength(100)]
        public string BankSWIFT { get; set; }

        [StringLength(100)]
        public string BankIBAN { get; set; }


        [StringLength(50)]
        public string PaymentType { get; set; }

        
        public int? LF_LoyaltyCardTypeID { get; set; }

        
        public int? LF_LoyaltyCardSchemesID { get; set; }

        [StringLength(50)]
        public string LoyaltyCardNO { get; set; }

        [DefaultValue("0")]
        public decimal LoyaltyCardEarnedPoints { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? LoyaltyCardPointsExpiryDate { get; set; }




        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }

        [DefaultValue("0")]
        public decimal CashAmntPaid { get; set; }
        [DefaultValue("0")]
        public decimal CreditCardAmntPaid { get; set; }
        [DefaultValue("0")]
        public decimal ChequeAmntPaid { get; set; }
        [DefaultValue("0")]
        public decimal BankTransferAmntPaid { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? DebitAmnt { get; set; }

        [DefaultValue("0")]
        public decimal LoyaltyCardRedeemedPoints { get; set; }
        [DefaultValue("0")]
        public decimal LoyaltyCardRedeemedPointsAmnt { get; set; }

        [DefaultValue("0")]
        public decimal CreditNoteAmnt { get; set; }


        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

        [NotMapped]
        [ForeignKey("LF_CreditCardTypeID")]
        public virtual LT_CreditCardType LT_CreditCardType { get; set; }

        [NotMapped]
        [ForeignKey("LF_LoyaltyCardTypeID")]
        public virtual LT_LoyaltyCardType LT_LoyaltyCardType { get; set; }


        [NotMapped]
        [ForeignKey("LF_LoyaltyCardSchemesID")]
        public virtual LT_LoyaltyCardSchemes LT_LoyaltyCardSchemes { get; set; }
        
        
        

       
       
    }
}
