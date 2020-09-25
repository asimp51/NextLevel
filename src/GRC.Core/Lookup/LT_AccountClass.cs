using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_AccountClass : BaseEntity
    {
        
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="Enter the Account Class Name")]
        [StringLength(50)]
        [Display(Name = "AccountClassNameEn", ResourceType = typeof(AppResources.AppLanguage))]
        [MaxLength(50,ErrorMessage ="Length cannot be more than 50")]
        public string AccountClassNameEn { get; set; }

        [Display(Name = "AccountClassNameAr", ResourceType = typeof(AppResources.AppLanguage))]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string AccountClassNameAr { get; set; }

        [Display(Name = "Pre_StartNum", ResourceType = typeof(AppResources.AppLanguage))]
        [MaxLength(6, ErrorMessage = "Length cannot be more than 6")]
        [StringLength(6)]
        public string Pre_StartNum { get; set; }


        [Display(Name = "LF_NatureOfAccountID", ResourceType = typeof(AppResources.AppLanguage))]
        [Required(ErrorMessage = "Select the Nature of Account")]
        public int LF_NatureOfAccountID { get; set; }



       
      

        [NotMapped]
        [ForeignKey("LF_NatureOfAccountID")]
        public virtual LT_NatureOfAccount LT_NatureOfAccount { get; set; }

     
       


    }
}
