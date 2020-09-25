using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.PUR
{
    public partial class PUR_PurchaseOrderLine1 : BaseEntity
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

        public int LF_FashionColor_ID { get; set; }

        public int LF_FashionSize_ID { get; set; }

        public decimal? QtyOrdered { get; set; }

        public decimal? UnitCostPrice { get; set; }

        public decimal? LineCostPrice { get; set; }

        [NotMapped]
        public virtual LT_FashionColor LT_FashionColor { get; set; }
        [NotMapped]
        public virtual LT_FashionSize LT_FashionSize { get; set; }

    }


}
