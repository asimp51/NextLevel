using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Bank : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [DisplayName("Country")]
        public int LF_CountryID { get; set; }



        [Required(ErrorMessage = "Enter the Bank Name")]
        [DisplayName("Bank Name En")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string BankNameEn { get; set; }

        [DisplayName("Bank Name Ar")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string BankNameAr { get; set; }

        [DisplayName("Brief Name")]
        [MaxLength(8, ErrorMessage = "Length cannot be more than 8")]
        [StringLength(8)]
        public string BreifName { get; set; }

        [DisplayName("Bank Note")]
        [MaxLength(200, ErrorMessage = "Length cannot be more than 200")]
        [StringLength(200)]
        public string BankNote { get; set; }





        [NotMapped]
        [ForeignKey("LF_CountryID")]
        public virtual LT_Country LT_Country { get; set; }
    }
}
