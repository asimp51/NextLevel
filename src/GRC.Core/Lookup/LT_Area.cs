using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Area : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [DisplayName("Region")]
        [Required(ErrorMessage = "Select the Region")]
        public int LF_RegionID { get; set; }

        [DisplayName("Area No")]
        [Required(ErrorMessage = "Enter the Area No")]
        public int AreaNO { get; set; }


        [NotMapped]
        [ForeignKey("LF_RegionID")]
        public virtual LT_Region LT_Region { get; set; }


       
    }
}
