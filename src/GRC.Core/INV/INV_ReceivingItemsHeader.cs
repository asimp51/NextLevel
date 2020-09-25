using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.PUR;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_ReceivingItemsHeader : BaseEntity
    {
       
        

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        public int LF_CompanyDivisionID { get; set; }

        [Key]
        [StringLength(30)]
        public string RefReceivingItemsNO { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefPurchaseOrderNO { get; set; }

        [Required]
        [StringLength(30)]
        public string SupplierCode { get; set; }

        public DateTime ReceivingItemsDate { get; set; }

        [DefaultValue("0")]
        public decimal? totPurchasingExpenses { get; set; }

        [DefaultValue("0")]
        public decimal totStockedItemsCost { get; set; }

        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }




        [NotMapped]
        [ForeignKey("LF_RefPurchaseOrderNO")]
        public virtual PUR_PurchaseOrderHeader PUR_PurchaseOrderHeader { get; set; }

        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }



    }
}
