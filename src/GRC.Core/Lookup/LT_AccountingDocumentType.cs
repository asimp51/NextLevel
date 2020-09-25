using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_AccountingDocumentType : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Document Code")]
        [DisplayName("Document Code")]
        [MaxLength(2, ErrorMessage = "Length cannot be more than 2")]
        [StringLength(2)]
        public string DocumentCode { get; set; }

        [Required(ErrorMessage = "Enter the Document Type")]
        [DisplayName("Document Type En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string DocumentTypeEn { get; set; }

        [DisplayName("Document Type Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string DocumentTypeAr { get; set; }

        [DefaultValue("0")]
        public int? LastSerialNo { get; set; }

        [DefaultValue("0")]
        public int? TemporarySerialNo { get; set; }



     

    }
}
