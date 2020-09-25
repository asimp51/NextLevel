using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_SupplierPaidInvoices 
    {
        [Key]
        public int ID { get; set; }

        [StringLength(30)]
        [Display(Name = "Supplier Code")]
        public string SupplierCode { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Payment Voucher No.")]
        public string PaymentVoucherNO { get; set; }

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
