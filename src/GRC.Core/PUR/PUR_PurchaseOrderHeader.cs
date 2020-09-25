using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.PUR
{
    public partial class PUR_PurchaseOrderHeader : BaseEntity
    {
       
        

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key]
        [StringLength(30)]
        public string RefPurchaseOrderNO { get; set; }

       
        public int? LF_CompanyDivisionID { get; set; }

        public byte RevisionNO { get; set; }

        public int LF_PurchaseOrderStatusID { get; set; }

        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime PurchaseOrderDate { get; set; }

        [Required]
        [StringLength(30)]
        public string SupplierCode { get; set; }

        [StringLength(50)]
        public string ShippingMethod { get; set; }

        [StringLength(250)]
        public string ShippingTerms { get; set; }

        [StringLength(255)]
        public string ShippingAddress { get; set; }

        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? EstimatedShippingDate { get; set; }

        [DefaultValue("0")]
        [DataType("decimal(18,3)")]
        public decimal ? totPurchaseOrderAmnt { get; set; }

        [DefaultValue("0")]
        [DataType("decimal(18,3)")]
        public decimal? AdditionalDiscountAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [DataType("decimal(18,3)")]
        public decimal? PurchaseOrderAmnt { get; set; }

        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }


        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

        [NotMapped]
        [ForeignKey("LF_PurchaseOrderStatusID")]
        public virtual LT_PurchaseOrderStatus LT_PurchaseOrderStatus { get; set; }


        
    }
}
