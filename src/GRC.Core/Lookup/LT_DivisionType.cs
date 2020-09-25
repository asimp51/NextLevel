using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_DivisionType : BaseEntity
    {
        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "Enter the Division Name")]
        [DisplayName("Division Name En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string DivisionNameEn { get; set; }


        [DisplayName("Division Name Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string DivisionNameAr { get; set; }

       
       
        

       
       
    }
}
