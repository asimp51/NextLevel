using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_GeneralLedgerHeader : BaseEntity
    {
      
        [Key]
        [StringLength(30)]
        [Display(Name = "Reference No")]
        public string GL_RefNO { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [DisplayName("Division")]

        public int LF_CompanyDivisionID { get; set; }


        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Transaction Date")]
        public DateTime GLTransDate { get; set; }

       
        [Display(Name = "Account Document Type ID")]
        public int? LF_AccountingDocumentTypeID { get; set; }

        [StringLength(3)]
        [Display(Name = "Account Document Type")]
        public string LF_AccountingDocumentType { get; set; }

        [StringLength(30)]
        [Display(Name = "Referance Document No.")]
        public string RefDocumentNO { get; set; }


        
        [Display(Name = "Payment Type ID")]
        [DefaultValue("0")]
        [Required(ErrorMessage = "Select the Payment Type")]
        public int LF_PaymentTypeID { get; set; }

       

        [StringLength(30)]
        [Display(Name = "Cheque/Bank NO")]
        public string ChequeOrBankTransfer_NO { get; set; }

        [Display(Name = "Cheque/Bank Dated ")]
        public DateTime? ChequeOrBankTransfer_Date { get; set; }

        [StringLength(100)]
        [Display(Name = "Cheque Bank Name")]
        public string ChequeBankName { get; set; }


        [StringLength(100)]
        [Display(Name = "Bank Name")]
        public string BankName { get; set; }

        [StringLength(100)]
        [Display(Name = "Bank Address")]
        public string BankAddress { get; set; }

        [StringLength(50)]
        [Display(Name = "Bank Branch")]
        public string BankBranch { get; set; }

        [StringLength(50)]
        [Display(Name = "Account No")]
        public string BankAccountNO { get; set; }

        [StringLength(100)]
        [Display(Name = "Account Holder Name")]
        public string BankAccountHolder { get; set; }

        [StringLength(50)]
        [Display(Name = "Swift Code")]
        public string BankSWIFT { get; set; }

        [StringLength(50)]
        [Display(Name = "IBAN No.")]
        public string BankIBAN { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Discount Amount")]
        public decimal? DiscountAmount { get; set; }

        [StringLength(25)]
        [Display(Name = "Credit Card No.")]
        public string CreditCardNo { get; set; }


       
        [Display(Name = "Credit Card Type")]
        public int? LF_CreditCardTypeID { get; set; }

        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Credit Card Expire Date")]
        public DateTime? CreditCardExpireDate { get; set; }

        [DefaultValue("0")]
        [Display(Name = "is Posted")]
        public bool? isPosted { get; set; }

        [StringLength(50)]
        [Display(Name = "Posted By")]
        public string PostedBy { get; set; }

        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Posted on")]
        public DateTime? PostedOn { get; set; }



        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

        [NotMapped]
        [ForeignKey("LF_AccountingDocumentTypeID")]
        public virtual LT_AccountingDocumentType LT_AccountingDocumentType { get; set; }


        [NotMapped]
        [ForeignKey("LF_PaymentTypeID")]
        public virtual LT_PaymentType LT_PaymentType { get; set; }

        [NotMapped]
        [ForeignKey("LF_CreditCardTypeID")]
        public virtual LT_CreditCardType LT_CreditCardType { get; set; }


        
        
    }
}
