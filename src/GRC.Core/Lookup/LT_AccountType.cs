using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_AccountType : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Account Type Code")]
        [DisplayName("Account Type Code")]
        [MaxLength(1, ErrorMessage = "Length cannot be more than 1")]
        [StringLength(1)]
        public string AccountTypeCode { get; set; }

        [Required(ErrorMessage = "Enter the Account Type Name")]
        [DisplayName("Account Type Name En")]
        [MaxLength(30, ErrorMessage = "Length cannot be more than 30")]
        [StringLength(30)]
        public string AccountTypeNameEn { get; set; }
        [DisplayName("Account Type Name Ar")]
        [MaxLength(30, ErrorMessage = "Length cannot be more than 30")]
        [StringLength(30)]
        public string AccountTypeNameAr { get; set; }
        [DisplayName("Account Level")]
        [Required(ErrorMessage = "Please Selec the Account Level")]

        public int AccountLevel { get; set; }

        

      
     
    }
}
