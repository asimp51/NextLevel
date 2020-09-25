using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.POS
{
    public partial class POS_SalesLine 
    {
        public int ID { get; set; }

        [Required]
        [StringLength(30)]
      
        public string LF_RefSaleNO { get; set; }

        [Required]
        [StringLength(30)]
        public string ItemVariantCode { get; set; }

        [StringLength(30)]
        public string SupplierCode { get; set; }

       
        public int? LF_MeasurementID { get; set; }

        [DefaultValue("0")]
        public decimal? QtySold { get; set; }

        [DefaultValue("0")]
        public decimal? UnitCostAmnt { get; set; }

        [DefaultValue("0")]
        public decimal? UnitSaleAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineCostAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineSaleAmnt { get; set; }

        [DefaultValue("0")]
        public decimal? LineDiscountAmnt { get; set; }

        [DefaultValue("0")]
        public decimal? UnitTaxAmnt { get; set; }

        [DefaultValue("0")]
        public decimal? QtyReturned { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineTaxAmnt { get; set; }


        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineNetAmnt { get; set; }

       
       

        public int? LF_ItemGroupID { get; set; }

        public int? LF_FashionSeasonID { get; set; }

        public int? LF_FashionExitID { get; set; }

        public int? LF_FashionCollectionID { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; }

        [StringLength(30)]
        public string CustomerCode { get; set; }

        [DefaultValue("0")]
        [Display(Name = "is Posted")]
        public bool isPosted { get; set; }


        [NotMapped]
        [ForeignKey("LF_FashionCollectionID")]
        public virtual LT_FashionCollection LT_FashionCollection { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionExitID")]
        public virtual LT_FashionExit LT_FashionExit { get; set; }

        [NotMapped]
        [ForeignKey("LF_ItemGroupID")]
        public virtual LT_ItemGroup LT_ItemGroup { get; set; }

        [NotMapped]
        [ForeignKey("LF_MeasurementID")]
        public virtual LT_Measurement LT_Measurement { get; set; }

        [NotMapped]
        [ForeignKey("LF_FashionSeasonID")]
        public virtual LT_FashionSeason LT_FashionSeason { get; set; }

        [NotMapped]
        [ForeignKey("LF_RefSaleNO")]
        public virtual POS_SalesHeader POS_SalesHeader { get; set; }
    }
}
