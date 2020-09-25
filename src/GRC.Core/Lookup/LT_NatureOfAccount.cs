using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_NatureOfAccount : BaseEntity
    {


        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "Enter the Nature Of Account")]
        [DisplayName("Nature Of Account")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string NatureOfAccount { get; set; }


        [Required(ErrorMessage = "Enter the Nature Brief")]
        [DisplayName("Nature Brief")]
        [MaxLength(4, ErrorMessage = "Length cannot be more than 4")]
        [StringLength(4)]
        public string NatureBreif { get; set; }

       

       
      
    }
}
