using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_ItemSubGroup : BaseEntity
    {
        public int Id { get; set; }

        public int LF_ItemGroupID { get; set; }

        [StringLength(6)]
        public string SubGroupCode { get; set; }

        [StringLength(100)]
        public string SubGroupEn { get; set; }

        [StringLength(100)]
        public string SubGroupAr { get; set; }


        [NotMapped]
        [ForeignKey("LF_ItemGroupID")]
        public virtual LT_ItemGroup LT_ItemGroup { get; set; }
    }
}
