using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_SupplierGroupType : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Supplier Group Type")]
        [DisplayName("Supplier Group Type En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string SupplierGroupTypeEn { get; set; }

        [DisplayName("Supplier Group Type Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string SupplierGroupTypeAr { get; set; }

        

       
       
    }
}
