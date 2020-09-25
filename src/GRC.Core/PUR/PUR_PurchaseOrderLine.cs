using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.PUR
{
    public partial class PUR_PurchaseOrderLine 
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefPurchaseOrderNO { get; set; }

        [StringLength(50)]
        public string ItemVariantCode { get; set; }

        [Required]
        [StringLength(30)]
        public string ItemCode { get; set; }

        public int LF_FashionColorID { get; set; }

        public int LF_FashionSizeID { get; set; }

        [DefaultValue("0")]
        public int QtyOrdered { get; set; }

        [DefaultValue("0")]
        [DataType("decimal(18,3)")]
        public decimal? UnitCostPrice { get; set; }

        [DefaultValue("0")]
        [DataType("decimal(18,3)")]
        public decimal? LineCostPrice { get; set; }


        [DefaultValue("0")]
        [DataType("decimal(18,3)")]
        public decimal? InitialSellingPrice { get; set; }


        [NotMapped]
        [ForeignKey("LF_FashionColorID")]
        public virtual LT_FashionColor LT_FashionColor { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionSizeID")]
        public virtual LT_FashionSize LT_FashionSize { get; set; }

        [NotMapped]
        [ForeignKey("LF_RefPurchaseOrderNO")]
        public virtual PUR_PurchaseOrderHeader PUR_PurchaseOrderHeader { get; set; }
    }
}
