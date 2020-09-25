using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Tax : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [DisplayName("Tax Group")]
        public int LF_TaxGroupID { get; set; }

        [Required(ErrorMessage = "Enter the Tax Code")]
        [DisplayName("Tax Code")]
        [MaxLength(16, ErrorMessage = "Length cannot be more than 16")]
        [StringLength(16)]
        public string TaxCode { get; set; }

        [Required(ErrorMessage = "Enter the Tax Name")]
        [DisplayName("Tax Name En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string TaxNameEn { get; set; }

        [Required(ErrorMessage = "Enter the Tax Name")]
        [DisplayName("Tax Name Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string TaxNameAr { get; set; }

        [DefaultValue("0")]
        public decimal? Rate { get; set; }

        [Display(Name = "Code")]
        public string AccountCode { get; set; }


        [NotMapped]
        [ForeignKey("LF_TaxGroupID")]
        public virtual LT_TaxGroup LT_TaxGroup { get; set; }

        
       

       
    }
}
