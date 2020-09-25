using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.POS;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_CreditNoteHeader : BaseEntity
    {
       
        
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key]
        [StringLength(30)]
        public string RefCreditNoteNO { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefSaleNO { get; set; }

        public int LF_CompanyDivisionID { get; set; }

        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; }

        [Required]
        [StringLength(30)]
        public string CustomerCode { get; set; }

        [DefaultValue("0")]
        public decimal DiscountAmnt { get; set; }

        [DefaultValue("0")]
        public decimal totCreditNoteAmnt { get; set; }

        [DefaultValue("0")]
        public decimal totCreditNoteCost { get; set; }

        [DefaultValue("0")]
        public decimal totCreditNotePaidAmnt { get; set; }


        [DefaultValue("0")]
        public decimal LoyaltyCardReturnedPoints { get; set; }

        [DefaultValue("0")]
        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }


        [NotMapped]
        [ForeignKey("LF_RefSaleNO")]
        public virtual POS_SalesHeader POS_SalesHeader { get; set; }

        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

        

        

       
        
    }
}
