using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMISOS_FMIS.Models.POS
{
    public partial class POS_TrialReturnLine
    {
        public int ID { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefTrialReturnNO { get; set; }

        [Required]
        [StringLength(30)]
        public string ItemVariantCode { get; set; }

        [DefaultValue("0")]
        public decimal QtyReturned { get; set; }

        [DefaultValue("0")]
        public decimal UnitCostAmnt { get; set; }

        [DefaultValue("0")]
        public decimal UnitSaleAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineCostAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineSaleAmnt { get; set; }

        [DefaultValue("0")]
        public decimal LineDiscountAmnt { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? LineNetAmnt { get; set; }

        public int? LF_MeasurementID { get; set; }

        public int? LF_ItemGroupID { get; set; }

        public int? LF_FashionSeasonID { get; set; }

        public int? LF_FashionExitID { get; set; }

        public int? LF_FashionCollectionID { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; }

        [StringLength(30)]
        public string CustomerCode { get; set; }

        [StringLength(30)]
        public string SupplierCode { get; set; }

        [DefaultValue("0")]
        [Display(Name = "is Posted")]
        public bool isPosted { get; set; }



        [NotMapped]
        [ForeignKey("LF_RefTrialReturnNO")]
        public virtual POS_TrialReturnHeader POS_TrialReturnHeader { get; set; }

    }
}
