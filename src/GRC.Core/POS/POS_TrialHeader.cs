using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.POS
{
    public partial class POS_TrialHeader : BaseEntity
    {
        

        [Key]
        [StringLength(30)]
        public string RefTrialNO { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int LF_CompanyDivisionID { get; set; }


        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; }

        [Required]
        [StringLength(30)]
        public string CustomerCode { get; set; }

        [DefaultValue("0")]
        public decimal AdditionalDiscountAmnt { get; set; }

        [DefaultValue("0")]
        public decimal totInvoiceAmnt { get; set; }

        [DefaultValue("0")]
        public decimal? totInvoiceCost { get; set; }
        [DefaultValue("0")]
        public bool isFullReturned { get; set; }

        [Required]
        [StringLength(50)]
        public string SalesPerson { get; set; }

        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }

        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }


        [NotMapped]
        public virtual ICollection<POS_TrialLine> POS_TrialLine { get; set; }
    }
}
