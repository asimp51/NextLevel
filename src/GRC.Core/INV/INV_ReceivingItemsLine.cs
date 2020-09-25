using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_ReceivingItemsLine 
    {
        public int ID { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefReceivingItemsNO { get; set; }

        [StringLength(50)]
        public string ItemVariantCode { get; set; }

        [Required]
        [StringLength(30)]
        public string ItemCode { get; set; }

        public int LF_FashionColorID { get; set; }

        public int LF_FashionSizeID { get; set; }

        [DefaultValue("0")]
        public decimal? QtyOrdered { get; set; }

        [DefaultValue("0")]
        public decimal? OrderUnitCostPrice { get; set; }

        [DefaultValue("0")]
        public decimal? QtyReceived { get; set; }

        [DefaultValue("0")]
        public decimal? QtyRejected { get; set; }

        [DefaultValue("0")]
        public decimal? QtyStocked { get; set; }

        [DefaultValue("0")]
        public decimal? QtyBalanced { get; set; }

        [DefaultValue("0")]
        public decimal? UnitCostPrice { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineCostPrice { get; set; }

        [NotMapped]
        [ForeignKey("LF_RefReceivingItemsNO")]
        public virtual INV_ReceivingItemsHeader INV_ReceivingItemsHeader { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionColorID")]
        public virtual LT_FashionColor LT_FashionColor { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionSizeID")]
        public virtual LT_FashionSize LT_FashionSize { get; set; }
    }
}
