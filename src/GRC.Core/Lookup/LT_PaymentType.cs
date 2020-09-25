using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_PaymentType : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Payment Type")]
        [DisplayName("Payment Type En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string PaymentTypeEn { get; set; }


        [DisplayName("Payment Type Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string PaymentTypeAr { get; set; }

        [DisplayName("Payment Type Logo")]
        public byte[] PaymentTypeLogo { get; set; }


        //[StringLength(30, MinimumLength = 6, ErrorMessage = "Account Code cannot be longer than 30 Char /Less than 6 characters.")]
        [Display(Name = "Account Code")]
        public string AccountCode { get; set; }




    }
}
