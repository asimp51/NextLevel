using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.INV;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_PurchaseInvoicesLine 
    {
        public int ID { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefPurchaseInvoiceNO { get; set; }

        [StringLength(50)]
        public string ItemVariantCode { get; set; }

        [Required]
        [StringLength(30)]
        public string ItemCode { get; set; }

        public int LF_FashionColorID { get; set; }

        public int LF_FashionSizeID { get; set; }

        [DefaultValue("0")]
        public decimal? QtyStocked { get; set; }

        [DefaultValue("0")]
        public decimal? UnitCostPrice { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineCostPrice { get; set; }




        [NotMapped]
        [ForeignKey("LF_RefPurchaseInvoiceNO")]
        public virtual FIN_PurchaseInvoicesHeader FIN_PurchaseInvoicesHeader { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionColorID")]
        public virtual LT_FashionColor LT_FashionColor { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionSizeID")]
        public virtual LT_FashionSize LT_FashionSize { get; set; }

        [NotMapped]
        [ForeignKey("ItemCode")]
        public virtual INV_Items INV_Items { get; set; }

        [NotMapped]
        [ForeignKey("ItemVariantCode")]
        public virtual INV_StockMain INV_StockMain { get; set; }
    }
}
