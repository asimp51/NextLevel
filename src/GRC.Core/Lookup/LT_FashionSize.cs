using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_FashionSize : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [StringLength(20)]
        public string Size { get; set; }

        
    }
}
