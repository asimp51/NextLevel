using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Assets;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_Items : BaseEntity
    {
        
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key]
        [StringLength(30)]
        public string ItemCode { get; set; }

        public int? LF_Assets_CategeoriesID { get; set; }

        [StringLength(30)]
        public string SupplierCode { get; set; }

        [Required]
        [StringLength(100)]
        public string ItemNameEn { get; set; }

        [StringLength(100)]
        public string ItemNameAr { get; set; }

        [StringLength(50)]
        public string ItemCode_BySupplier { get; set; }

        [StringLength(100)]
        public string ItemName_BySupplier { get; set; }

        public int? LF_FashionSeasonID { get; set; }

        public int? LF_FashionCollectionID { get; set; }

        public int? LF_ItemGroupID { get; set; }

        public int? LF_FashionExitID { get; set; }

        public int? LF_MeasurementID { get; set; }


        [DefaultValue("0")]
        public bool? Packaged { get; set; }


        [DefaultValue("0")]
        public bool? isTax { get; set; }


        [NotMapped]
        [ForeignKey("LF_Assets_CategeoriesID")]
        public virtual Assets_Categeories Assets_Categeories { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionCollectionID")]
        public virtual LT_FashionCollection LT_FashionCollection { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionExitID")]
        public virtual LT_FashionExit LT_FashionExit { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionSeasonID")]
        public virtual LT_FashionSeason LT_FashionSeason { get; set; }

        [NotMapped]
        [ForeignKey("LF_ItemGroupID")]
        public virtual LT_ItemGroup LT_ItemGroup { get; set; }


        [NotMapped]
        [ForeignKey("LF_MeasurementID")]
        public virtual LT_Measurement LT_Measurement { get; set; }

        [NotMapped]
        public virtual ICollection<INV_StockMain> INV_StockMain { get; set; }

    }
}
