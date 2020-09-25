using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Templete : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Template Name")]
        [DisplayName("Template Name En")]
        public string TempleteNameEn { get; set; }
        [DisplayName("Template Name Ar")]

        public string TempleteNameAr { get; set; }


        [DisplayName("Updatable")]
        public bool? isUpdatable { get; set; }

        [DisplayName("Deletable")]
        public bool? isDeletable { get; set; }

        [DisplayName("Changable")]
        public bool? isChangable { get; set; }

        [DisplayName("Duplicatable")]
        public bool? isDuplicatable { get; set; }


        
        
    }
}
