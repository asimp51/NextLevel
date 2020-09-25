using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_StockMain : BaseEntity
    {
        
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key]
        [StringLength(50)]
        public string ItemVariantCode { get; set; }

        [Required]
        [StringLength(30)]
        public string ItemCode { get; set; }

        public int LF_FashionColorID { get; set; }

        public int LF_FashionSizeID { get; set; }

        [DefaultValue("0")]
        public decimal? OpenItemCost { get; set; }

        [DefaultValue("0")]
        public decimal? CurrentItemCost { get; set; }

        [DefaultValue("0")]
        public decimal? InitialSellingPrice { get; set; }

        [DefaultValue("0")]
        public decimal? OpenQty { get; set; }

        [DefaultValue("0")]
        public decimal? QtyOnHand { get; set; }

        [DefaultValue("0")]
        public decimal? QtyOnTrial { get; set; }

        [DefaultValue("0")]
        public decimal? QtyInOrder { get; set; }

        [DefaultValue("0")]
        public decimal? QtyBooked { get; set; }

        [DefaultValue("0")]
        public decimal? ReorderLevel { get; set; }

        [DefaultValue("0")]
        public decimal? ReorderQty { get; set; }

        [DefaultValue("0")]
        public decimal? ItemCostBySupplier { get; set; }

        [StringLength(30)]
        [Display(Name = "LocalVariantCode")]
        public string LocalVariantCode { get; set; }

        [DefaultValue("0")]
        public decimal? tmpItemCost { get; set; }



        [NotMapped]
        [ForeignKey("ItemCode")]
        public virtual INV_Items INV_Items { get; set; }

        

        [NotMapped]
        [ForeignKey("LF_FashionColorID")]
        public virtual LT_FashionColor LT_FashionColor { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionSizeID")]
        public virtual LT_FashionSize LT_FashionSize { get; set; }

        [NotMapped]
        public virtual ICollection<INV_StockBranches> INV_StockBranches { get; set; }



    }
}
