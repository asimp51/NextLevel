using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_FashionExit : BaseEntity
    {
        [Key]
        public int Id { get; set; }

       
        public int ExitCode { get; set; }

        
    }
}
