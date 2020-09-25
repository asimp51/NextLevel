using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.SystemMaintenance
{
    public class SM_UserPreferences : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [MaxLength(128)]
        [Required]
        public string UserId { get; set; }

        public string Language { get; set; } //Language for User
        public bool UseSideMenu { get; set; } //If the User wants to see Side Menu
        public bool UseTopMenu { get; set; }//If the User wants to see Top Menu
        public bool UseTiles { get; set; } //If the User wants to see Tiles

        //Add relation to AspnetUser
        [ForeignKey("UserId")]
        public virtual ApplicationUser ApplicationUser { get; set; }   
    }
}