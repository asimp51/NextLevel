using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.INV;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;
using System.ComponentModel;

namespace EMISOS_FMIS.Models.PUR
{
    public partial class PUR_PurchaseOrderHeader1 : BaseEntity
    {

        
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key]
        [StringLength(30)]
        public string RefPurchaseOrderNO { get; set; }


        public int LF_CompanyDivisionID { get; set; }

        public byte RevisionNO { get; set; }


        public int LF_PurchaseOrderStatus_ID { get; set; }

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

        public DateTime? EstimatedShippingDate { get; set; }
        public decimal totPurchaseOrderAmnt { get; set; }

        public decimal AdditionalDiscountAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? PurchaseOrderAmnt { get; set; }

        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }


        //  public virtual ICollection<INV_ReceivingItemsHeader> INV_ReceivingItemsHeader { get; set; }

        //  public virtual LT_PurchaseOrderStatus LT_PurchaseOrderStatus { get; set; }


        //  public virtual ICollection<PUR_PurchaseOrderLine1> PUR_PurchaseOrderLine1 { get; set; }

        //public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }
        [NotMapped]
        public virtual LT_PurchaseOrderStatus LT_PurchaseOrderStatus { get; set; }
        [NotMapped]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }
    }
}
