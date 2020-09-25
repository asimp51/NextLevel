using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_TaxGroup : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Description")]
        [DisplayName("Description En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string DescriptionEn { get; set; }

        [DisplayName("Description Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string DescriptionAr { get; set; }


        [DisplayName("Tax Applied To Shippings")]
        [DefaultValue("0")]
        public bool? TaxAppliedToShipping { get; set; }

        
      
    }
}
