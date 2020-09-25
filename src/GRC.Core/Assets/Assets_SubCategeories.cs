using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Assets
{
    public partial class Assets_SubCategeories : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        
        [Required(ErrorMessage = "Assets Cateogeory is required")]
        [Display(Name = "Assets Cateogeory")]
        public int? LF_AssetsCategeoryID { get; set; }

        [Required(ErrorMessage = "Assets Sub Cateogeory is required")]
        [Display(Name = "Assets Sub Cateogeory English")]
        [StringLength(50)]
        public string AssetSubCategeoryDescEn { get; set; }

        [Display(Name = "Assets Sub Cateogeory Arabic")]
        [StringLength(50)]
        public string AssetSubCategeoryDescAr { get; set; }


        [NotMapped]
        [ForeignKey("LF_AssetsCategeoryID")]
        public virtual Assets_Categeories Assets_Categeories { get; set; }
    }
}
