using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_StockTransferLine 
    {
        public int ID { get; set; }

        [Required]
        [StringLength(30)]
        public string TransferRefNO { get; set; }

        [Required]
        [StringLength(50)]
        public string ItemVariantCode { get; set; }


        public int? LF_MeasurementID { get; set; }

        [DefaultValue("0")]
        public decimal? QtyTransfered { get; set; }

        [DefaultValue("0")]
        public decimal? QtyDebit { get; set; }

        [DefaultValue("0")]
        public decimal? QtyCredit { get; set; }

        [DefaultValue("0")]
        public decimal? UnitCostPrice { get; set; }

        [DefaultValue("0")]
        public decimal? InitialSellingPrice { get; set; }

        [DefaultValue("0")]
        public decimal? CurrentSellingPrice { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ? TransferDate { get; set; }

        


        [NotMapped]
        [ForeignKey("ItemVariantCode")]
        public virtual INV_StockMain INV_StockMain { get; set; }


        [NotMapped]
        [ForeignKey("TransferRefNO")]
        public virtual INV_StockTransferHeader INV_StockTransferHeader { get; set; }

        [NotMapped]
        [ForeignKey("LF_MeasurementID")]
        public virtual LT_Measurement LT_Measurement { get; set; }
    }
}
