using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_BankAccountType : BaseEntity
    {


        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Account Type")]
        [DisplayName("Account Type En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string AccountTypeEn { get; set; }

        [DisplayName("Account Type Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string AccountTypeAr { get; set; }

        

      
       
    }
}
