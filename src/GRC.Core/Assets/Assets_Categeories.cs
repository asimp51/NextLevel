using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Finance;

namespace EMISOS_FMIS.Models.Assets
{
    public partial class Assets_Categeories : BaseEntity
    {
      
        
        [Key]
        public int Id { get; set; }

        [StringLength(30)]
        [DisplayName("Account Code")]
        public string LF_AccountCode { get; set; }

        [Required(ErrorMessage = "Assets Cateogeory is required")]
        [Display(Name = "Assets Cateogeory English")]
        [StringLength(50)]
        public string AssetCategeoryDescEn { get; set; }


        [Display(Name = "Assets Cateogeory Arabic")]
        [StringLength(50)]
        public string AssetCategeoryDescAr { get; set; }



        [NotMapped]
        [ForeignKey("LF_AccountCode")]
        public virtual FIN_ChartOfAccount FIN_ChartOfAccount { get; set; }

      
        
       
      
    }
}
