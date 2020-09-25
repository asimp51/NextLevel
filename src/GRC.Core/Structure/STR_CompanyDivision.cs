using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Structure
{
    public partial class STR_CompanyDivision : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [DisplayName("Company")]
        [Required(ErrorMessage = "Company is Required")]
        public int LF_CompanyID { get; set; }


        [DisplayName("Division")]
        [Required(ErrorMessage = "Division is Required")]
        public int LF_DivisionID { get; set; }

        [DisplayName("Parent Division")]
        public int? ParentDivisionID { get; set; }

        [Required(ErrorMessage = "Enter the Division Code")]
        [DisplayName("Division Code")]
        [MaxLength(10, ErrorMessage = "Length cannot be more than 10")]
        [StringLength(10)]
        public string DivisionCode { get; set; }

        [Required(ErrorMessage = "Enter the Division Name")]
        [DisplayName("Division Name En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string DivisionNameEn { get; set; }

        [DisplayName("Division Name Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string DivisionNameAr { get; set; }
        
        [DisplayName("Contact Person P")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string ContactPerson_P { get; set; }

        [DisplayName("Contact Person S")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string ContactPerson_S { get; set; }

        [DisplayName("Contact Tel P")]
        [MaxLength(15, ErrorMessage = "Length cannot be more than 15")]
        [StringLength(15)]
        public string ContactTel_P { get; set; }

        [DisplayName("Contact Tel S")]
        [MaxLength(15, ErrorMessage = "Length cannot be more than 15")]
        [StringLength(15)]
        public string ContactTel_S { get; set; }

        [DisplayName("Contact Fax P")]
        [MaxLength(15, ErrorMessage = "Length cannot be more than 15")]
        [StringLength(15)]
        public string ContactFax_P { get; set; }

        [DisplayName("Contact Fax S")]
        [MaxLength(15, ErrorMessage = "Length cannot be more than 15")]
        [StringLength(15)]
        public string ContactFax_S { get; set; }

        [DisplayName("Contact Mobile P")]
        [MaxLength(15, ErrorMessage = "Length cannot be more than 15")]
        [StringLength(15)]
        public string ContactMobil_P { get; set; }

        [DisplayName("Contact Mobile S")]
        [MaxLength(15, ErrorMessage = "Length cannot be more than 15")]
        [StringLength(15)]
        public string ContactMobil_S { get; set; }

        [DisplayName("Cost Centre")]
        public bool? isCostCentre { get; set; }

        [DisplayName("Organization Structure")]
        public bool? isOrginizationStructure { get; set; }

        [DisplayName("Warehouse")]
        public bool? isWarehouse { get; set; }

        [DisplayName("POS")]
        public bool? isPOS { get; set; }


        [DisplayName("LoyaltyCardAccountCode")]
        [MaxLength(30, ErrorMessage = "Length cannot be more than 15")]
        [StringLength(30)]
        public string LoyaltyCardAccountCode { get; set; }

        [DisplayName("Division Logo")]
        public byte[] DivisionLogo { get; set; }

        public string ReportHeader { get; set; }

        public string ReportFooter { get; set; }



        //  [NotMapped]
        [ForeignKey("LF_CompanyID")]
        public virtual STR_Company STR_Company { get; set; }


        [NotMapped]
        [ForeignKey("LF_DivisionID")]
        public virtual LT_DivisionType LT_DivisionType { get; set; }

    }
}
