using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Assets;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.INV;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_PricingSchemes : BaseEntity
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string SchemeEn { get; set; }

        [StringLength(100)]
        public string SchemeAr { get; set; }


        public int? LF_CompanyDivisionID { get; set; }

        public int? LF_FashionSeasonID { get; set; }

        public int? LF_FashionCollectionID { get; set; }

        public int? LF_Assets_CategeoriesID { get; set; }

        public int? LF_ItemGroupID { get; set; }


        [StringLength(30)]
        public string LF_ItemCode { get; set; }

        [StringLength(50)]
        public string LF_ItemVariantCode { get; set; }

        [DefaultValue("0")]
        public decimal NewSellingPrice { get; set; }

        [DefaultValue("0")]
        public decimal MarkupRate { get; set; }

        public decimal DiscountRate { get; set; }

        [DisplayName("Active From Date")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ActiveFromDate { get; set; }

        [DisplayName("Active To Date")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ActiveToDate { get; set; }

        

        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionSeasonID")]
        public virtual LT_FashionSeason LT_FashionSeason { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionCollectionID")]
        public virtual LT_FashionCollection LT_FashionCollection { get; set; }

        [NotMapped]
        [ForeignKey("LF_Assets_CategeoriesID")]
        public virtual Assets_Categeories Assets_Categeories { get; set; }

        [NotMapped]
        [ForeignKey("LF_ItemCode")]
        public virtual INV_Items INV_Items { get; set; }

        [NotMapped]
        [ForeignKey("LF_ItemVariantCode")]
        public virtual INV_StockMain INV_StockMain { get; set; }

        [NotMapped]
        [ForeignKey("LF_ItemGroupID")]
        public virtual LT_ItemGroup LT_ItemGroup { get; set; }
    }
}
