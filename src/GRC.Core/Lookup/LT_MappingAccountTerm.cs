using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_MappingAccountTerm : BaseEntity
    {
        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "Enter the Mapping Term")]
        [DisplayName("Mapping Term En")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string MappingTermEn { get; set; }

        [DisplayName("Mapping Term Ar")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string MappingTermAr { get; set; }


        [StringLength(1)]
        public string AccountType { get; set; }

       
    }
}
