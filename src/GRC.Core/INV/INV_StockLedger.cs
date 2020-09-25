using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_StockLedger : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //  [Column(Order = 0)]
        public int ID { get; set; }

        //[Key]
        //[Column(Order = 1)]
        [StringLength(30)]
        public string TransactionRefNO { get; set; }

        //[Key]
        //[Column(Order = 2)]
        public DateTime TransactionDate { get; set; }

        //[Key]
        //[Column(Order = 3)]
        // [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int? LF_AccountingDocumentTypeID { get; set; }

        //[Key]
        //[Column(Order = 4)]
        // [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_CompanyDivisionID { get; set; }
             public int LF_SourceCompanyDivisionID
        { get; set; }
        [StringLength(30)]
        public string RefDocumentNO { get; set; }

        //[Key]
        //[Column(Order = 5)]
        [StringLength(30)]
        public string ItemVariantCode { get; set; }

        //[Key]
        //[Column(Order = 6)]
        public decimal TransactionQty { get; set; }

        //[Key]
        //[Column(Order = 7)]
        public decimal ItemCost { get; set; }

        //[Key]
        //[Column(Order = 8)]
        public decimal ItemSellingPrice { get; set; }

        //[Key]
        //[Column(Order = 9)]
        //public byte StockBalanceEffectFactor { get; set; }

        //[Key]
        //[Column(Order = 10)]
        //  [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_MeasurementID { get; set; }

        //[Key]
        //[Column(Order = 11)]
        // [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_FashionSeasonID { get; set; }

        //[Key]
        //[Column(Order = 12)]
        //  [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_FashionCollectionID { get; set; }

        //[Key]
        // [Column(Order = 13)]
        //[DatabaseGenerated(DatabaseGeneratedOption.None)]
        //public int LF_Assets_CategeoriesID { get; set; }

        //[Key]
        //[Column(Order = 13)]
        //[DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_ItemGroupID { get; set; }

        //[Key]
        //[Column(Order = 14)]
        // [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_FashionExitID { get; set; }


        [StringLength(3)]
        [Display(Name = "Account Document Type")]
        public string LF_AccountingDocumentType { get; set; }

        [StringLength(30)]
        public string CustomerCode { get; set; }

        [StringLength(30)]
        public string SupplierCode { get; set; }
    }
}
