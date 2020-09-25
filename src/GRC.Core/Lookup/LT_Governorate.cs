using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Governorate : BaseEntity
    {


        [Key]
        public int Id { get; set; }


        [DisplayName("Country")]
        public int? LF_CountryID { get; set; }


        [Required(ErrorMessage = "Enter the Governorate")]
        [DisplayName("Governorate En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string GovernorateEN { get; set; }

        [DisplayName("Governorate Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string GovernorateAR { get; set; }





        [NotMapped]
        [ForeignKey("LF_CountryID")]
        public virtual LT_Country LT_Country { get; set; }


    }
}
