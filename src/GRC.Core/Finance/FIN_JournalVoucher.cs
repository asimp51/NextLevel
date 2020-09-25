using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_JournalVoucher : BaseEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Key]
        [StringLength(30)]
        public string RefJournalVoucherNO { get; set; }

        public int LF_CompanyDivisionID { get; set; }


        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; }

        [StringLength(3)]
        public string LF_AccountingDocumentType { get; set; }

        [StringLength(1)]
        public string AccountType { get; set; }

        [Required]
        [StringLength(30)]
        public string AccountCode { get; set; }

        [DefaultValue("0")]
        [Column(TypeName = "numeric")]
        public decimal totDebit { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        public decimal totCredit { get; set; }

        [DefaultValue("0")]
        [Column(TypeName = "numeric")]
        public decimal totSettelledDebit { get; set; }

        [DefaultValue("0")]
        [Column(TypeName = "numeric")]
        public decimal totSettelledCredit { get; set; }

        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }

       

        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? JournalVoucherDebitBalance { get; set; }

        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? JournalVoucherCreditBalance { get; set; }


        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }
    }
}
