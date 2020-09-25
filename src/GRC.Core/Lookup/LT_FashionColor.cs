using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.PUR;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_FashionColor : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [StringLength(20)]
        public string ColorCode { get; set; }

        [StringLength(50)]
        public string ColorEn { get; set; }

        [StringLength(50)]
        public string ColorAr { get; set; }

    }
}
