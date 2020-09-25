using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_CustomerPaidInvoices 
    {
        [Key]
        public int ID { get; set; }

        [StringLength(30)]
        [Display(Name = "Customer Code")]
        public string CustomerCode { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Receipt Voucher No.")]
        public string ReceiptVoucherNO { get; set; }

        [Required]
        [StringLength(30)]
        public string PaidInvoiceNO { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        [DefaultValue("0")]
        public bool? isOpenBalance { get; set; }
    }
}
