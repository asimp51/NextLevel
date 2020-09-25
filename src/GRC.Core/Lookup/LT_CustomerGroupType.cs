using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_CustomerGroupType : BaseEntity
    {


        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "Enter the Customer Group Type")]
        [DisplayName("Customer Group Type En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string CustomerGroupTypeEn { get; set; }

        [DisplayName("Customer Group Type Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string CustomerGroupTypeAr { get; set; }

       

       
   
    }
}
