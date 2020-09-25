using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Region : BaseEntity
    {


        [Key]
        public int Id { get; set; }

        [DisplayName("Governorate")]
        public int LF_GovernorateID { get; set; }

        [Required(ErrorMessage = "Enter the Region")]
        [DisplayName("Region En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string RegionEN { get; set; }


        [DisplayName("Region Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string RegionAR { get; set; }

        [NotMapped]
        [ForeignKey("LF_GovernorateID")]
        public virtual LT_Governorate LT_Governorate { get; set; }



    }
}
