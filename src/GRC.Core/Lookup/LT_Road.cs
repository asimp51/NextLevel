using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Road : BaseEntity
    {

        [Key]
        public int Id { get; set; }


        [DisplayName("Area")]
        public int? LT_AreaID { get; set; }
        [DisplayName("Road No")]
        public int RoadNO { get; set; }

        [Required(ErrorMessage = "Enter the Road Name")]
        [DisplayName("Road Name En")]
        [MaxLength(80, ErrorMessage = "Length cannot be more than 80")]
        [StringLength(80)]
        public string RoadNameEn { get; set; }

        [DisplayName("Road Name Ar")]
        [MaxLength(80, ErrorMessage = "Length cannot be more than 80")]
        [StringLength(80)]
        public string RoadNameAr { get; set; }

        [NotMapped]
        [ForeignKey("LT_AreaID")]
        public virtual LT_Area LT_Area { get; set; }


      
    }
}
