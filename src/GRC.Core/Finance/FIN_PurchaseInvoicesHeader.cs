using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_PurchaseInvoicesHeader : BaseEntity
    {
       
       

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public int LF_CompanyDivisionID { get; set; }

        [Key]
        [StringLength(30)]
        public string RefPurchaseInvoiceNO { get; set; }

        [StringLength(30)]
        public string LF_PurchaseOrderNO { get; set; }

        [Required]
        [StringLength(30)]
        public string SupplierCode { get; set; }

        [Required]
        [StringLength(30)]
        public string SupplierInvoiceNO { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime InvoiceDueDate { get; set; }

        [DefaultValue("0")]
        public decimal totInvoiceAmnt { get; set; }

        [DefaultValue("0")]
        public decimal InvoiceAdditionalDiscount { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal netInvoiceAmount { get; set; }

        public decimal totPaidAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? InvoiceBalance { get; set; }

        public int LF_PurchaseInvoiceStatusID { get; set; }

        [StringLength(30)]
        public string LF_RefReceivingItemsNO { get; set; }

        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime PurchaseInvoiceDate { get; set; }


        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }


        [NotMapped]
        [ForeignKey("LF_PurchaseInvoiceStatusID")]
        public virtual LT_PurchaseInvoiceStatus LT_PurchaseInvoiceStatus { get; set; }

       
        
    }
}
