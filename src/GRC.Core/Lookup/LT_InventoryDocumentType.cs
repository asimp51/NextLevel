using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_InventoryDocumentType : BaseEntity
    {
        public int Id { get; set; }

        [Required]
        [StringLength(2)]
        public string DocumentCode { get; set; }

        [Required]
        [StringLength(50)]
        public string DocumentTypeEn { get; set; }

        [StringLength(50)]
        public string DocumentTypeAr { get; set; }

        public int LastSerialNo { get; set; }

        public byte FactorEffect { get; set; }

       
    }
}
