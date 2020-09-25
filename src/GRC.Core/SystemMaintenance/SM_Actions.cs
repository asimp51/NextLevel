using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.SystemMaintenance
{
    public class SM_Actions : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Display(Name = "ActionNameAr", ResourceType = typeof(AppResources.AppLanguage))]
        public string ActionNameAr { get; set; }
        [Display(Name = "ActionNameEn", ResourceType = typeof(AppResources.AppLanguage))]
        public string ActionNameEn { get; set; }

       
    }
}