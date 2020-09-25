using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_CreditCardType : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Credit Card")]
        [DisplayName("Credit Card En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string CreditCardEn { get; set; }

        [DisplayName("Credit Card Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string CreditCardAr { get; set; }

        [DisplayName("Credit Card Logo")]
        public byte[] CreditCardLogo { get; set; }


        //[StringLength(30, MinimumLength = 6, ErrorMessage = "Account Code cannot be longer than 30 Char /Less than 6 characters.")]
        [Display(Name = "Card Account Code")]
        public string AccountCode { get; set; }


       

      
       
    }
}
