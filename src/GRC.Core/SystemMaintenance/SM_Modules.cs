using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.SystemMaintenance
{
    public class SM_Modules : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string ModuleNameEn { get; set; }

        [Required]
        public string ModuleNameAr { get; set; }
        public string Icon { get; set; }
        public string TextColor { get; set; }
        public string BackgroundColor { get; set; }
        public string RoutePath { get; set; }
        public string ModuleActions { get; set; }
        public int OrderSequence { get; set; }
        public int? ParentModuleID { get; set; }
        public bool isMenu { get; set; }
       
    }
}