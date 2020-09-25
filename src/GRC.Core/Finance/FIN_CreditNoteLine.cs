using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.INV;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_CreditNoteLine 
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefCreditNoteNO { get; set; }

        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; }

        [StringLength(30)]
        public string CustomerCode { get; set; }

        [Required]
        [StringLength(50)]
        public string ItemVariantCode { get; set; }



        [DefaultValue("0")]
        public decimal QtyReturned { get; set; }

        [DefaultValue("0")]
        public decimal UnitCostAmnt { get; set; }

        [DefaultValue("0")]
        public decimal UnitSaleAmnt { get; set; }

        [DefaultValue("0")]
        public decimal LineDiscountAmnt { get; set; }

        [DefaultValue("0")]
        public decimal LoyaltyCardReturnedPoints { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineCostAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineSaleAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineNetAmnt { get; set; }

      
        public int LF_MeasurementID { get; set; }

        public int LF_FashionSeasonID { get; set; }

        public int LF_FashionCollectionID { get; set; }

      

        public int LF_ItemGroupID { get; set; }

        public int LF_FashionExitID { get; set; }

        [DefaultValue("0")]
        [Display(Name = "is Posted")]
        public bool isPosted { get; set; }


        [NotMapped]
        [ForeignKey("LF_RefCreditNoteNO")]
        public virtual FIN_CreditNoteHeader FIN_CreditNoteHeader { get; set; }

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
        [ForeignKey("ItemVariantCode")]
        public virtual INV_StockMain INV_StockMain { get; set; }



    }
}
