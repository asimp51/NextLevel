using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.SystemMaintenance
{
    public class SM_RolePermissions : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(128)]
        public string RoleId { get; set; }

        [Required]
        public int ActionId { get; set; }

        [Required]
        public int ModuleId { get; set; }

        //public bool isActive { get; set; }

        [ForeignKey("ActionId")]
        public virtual SM_Actions Actions { get; set; }


        [ForeignKey("RoleId")]
        public virtual ApplicationRole ApplicationRole { get; set; }

        [ForeignKey("ModuleId")]
        public virtual SM_Modules Modules { get; set; }
    }
}