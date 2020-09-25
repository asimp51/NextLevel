using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_GeneralLedgerLine 
    {
        //[DatabaseGenerated(DatabaseGeneratedOption.None)]  // I added this https://stackoverflow.com/questions/24605152/a-dependent-property-in-a-referentialconstraint-is-mapped-to-a-store-generated-c
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "GL_RefNO")]
        public string LF_GL_RefNO { get; set; }


       
        [Display(Name = "Mapping Account Term")]
        public int LF_MappingAccountTermID { get; set; }

        [Display(Name = "Account Code")]
        [StringLength(30)]
        public string AccountCode { get; set; }

        [StringLength(1)]
        [Display(Name = "Account Type")]
        public string AccountType { get; set; }

        [Display(Name = "Description")]
        [StringLength(100)]
        public string Description { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Debit")]
        public decimal? Debit { get; set; }


        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Credit")]
        public decimal? Credit { get; set; }

       
        [Display(Name = "Account Document Type ID")]
        public int? LF_AccountingDocumentTypeID { get; set; }

        [StringLength(3)]
        [Display(Name = "Account Document Type")]
        public string LF_AccountingDocumentType { get; set; }

        [Display(Name = "Payment Type ID")]
        public int? LF_PaymentTypeID { get; set; }

        [StringLength(50)]
        [Display(Name = "Payment Type")]
        public string PaymentType { get; set; }


        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "TransactionDate")]
        public DateTime? TransactionDate { get; set; }

        [DefaultValue("0")]
        [Display(Name = "is Posted")]
        public bool isPosted { get; set; }



        [NotMapped]
        [ForeignKey("LF_GL_RefNO")]
        public virtual FIN_GeneralLedgerHeader FIN_GeneralLedgerHeader { get; set; }

        [NotMapped]
        [ForeignKey("LF_MappingAccountTermID")]
        public virtual LT_MappingAccountTerm LT_MappingAccountTerm { get; set; }

        [NotMapped]
        [ForeignKey("LF_AccountingDocumentTypeID")]
        public virtual LT_AccountingDocumentType LT_AccountingDocumentType { get; set; }

        [NotMapped]
        [ForeignKey("LF_PaymentTypeID")]
        public virtual LT_PaymentType LT_PaymentType { get; set; }

    }
}
