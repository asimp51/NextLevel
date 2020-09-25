using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_ReceivingItemsExpenses : BaseEntity
    {
        public int ID { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefReceivingItemsNO { get; set; }

        [DefaultValue("0")]
        public int ? LF_PurchasingExpensesID { get; set; }

        [DefaultValue("0")]
        public decimal? ExpenseAmnt { get; set; }


        [NotMapped]
        [ForeignKey("LF_RefReceivingItemsNO")]
        public virtual INV_ReceivingItemsHeader INV_ReceivingItemsHeader { get; set; }

        [NotMapped]
        [ForeignKey("LF_PurchasingExpensesID")]
        public virtual LT_PurchasingExpenses LT_PurchasingExpenses { get; set; }
    }
}
