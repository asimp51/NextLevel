using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Structure
{
    public partial class STR_Company : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Company Code")]
        [DisplayName("Company Code")]
        [MaxLength(10, ErrorMessage = "Length cannot be more than 10")]
        [StringLength(10)]
        public string CompanyCode { get; set; }

        [Required(ErrorMessage = "Enter the Company Name")]
        [DisplayName("Company Name En")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 200")]
        [StringLength(100)]
        public string CompanyNameEn { get; set; }


        [DisplayName("Company Name Ar")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 200")]
        [StringLength(100)]
        public string CompanyNameAr { get; set; }

        [DisplayName("Unit Address")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string Unit_Address { get; set; }

        [Display(Name = "(Building/Complex/Compound) NO.")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string Building { get; set; }

        [DisplayName("Full Address")]
        [MaxLength(200, ErrorMessage = "Length cannot be more than 200")]
        [StringLength(200)]
        public string FullAddress { get; set; }

        [DisplayName("Country")]
        public int? LF_CountryID { get; set; }

        [Display(Name = "Governorate/Province")]
        public int? LF_GovernorateID { get; set; }

        [Display(Name = "Region/City")]
        public int? LF_RegionID { get; set; }

        [Display(Name = "Area/Block")]
        public int? LF_AreaNO { get; set; }

        [Display(Name = "Road/Street/Avenu")]
        public int? LF_RoadNO { get; set; }

        [DisplayName("POB")]
        [MaxLength(75, ErrorMessage = "Length cannot be more than 75")]
        [StringLength(75)]
        public string POB { get; set; }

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

        [DisplayName("Contact Email P")]
        [MaxLength(75, ErrorMessage = "Length cannot be more than 75")]
        [StringLength(75)]
        public string ContactEmail_P { get; set; }

        [DisplayName("Contact Email S")]
        [MaxLength(75, ErrorMessage = "Length cannot be more than 75")]
        [StringLength(75)]
        public string ContactEmail_S { get; set; }

        [MaxLength(75, ErrorMessage = "Length cannot be more than 75")]
        [StringLength(75)]
        public string WebSite { get; set; }

        [DisplayName("Bank Details")]
        [MaxLength(255, ErrorMessage = "Length cannot be more than 255")]
        [StringLength(255)]
        public string BankDetails { get; set; }


        [DisplayName("Company Logo")]
        public byte[] CompanyLogo { get; set; }







        [NotMapped]
        [ForeignKey("LF_CountryID")]
        public virtual LT_Country LT_Country { get; set; }


        [NotMapped]
        [ForeignKey("LF_GovernorateID")]
        public virtual LT_Governorate LT_Governorate { get; set; }

        [NotMapped]
        [ForeignKey("LF_RegionID")]
        public virtual LT_Region LT_Region { get; set; }


        [NotMapped]
        [ForeignKey("LF_AreaNO")]
        public virtual LT_Area LT_Area { get; set; }

        [NotMapped]
        [ForeignKey("LF_RoadNO")]
        public virtual LT_Road LT_Road { get; set; }


       


    }
}
