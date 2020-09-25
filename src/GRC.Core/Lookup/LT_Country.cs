using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Country : BaseEntity
    {


        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter the Country Name")]
        [DisplayName("Country Name English")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string CountryEnglishName { get; set; }

        [DisplayName("Country Name Arabic")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string CountryArabicName { get; set; }

        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string Capital { get; set; }

        [DisplayName("Nationality Ar")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string NationalityDescAr { get; set; }

        [DisplayName("Nationality En")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string NationalityDescEn { get; set; }

        public bool? isGCC { get; set; }

        [Required(ErrorMessage = "Enter the IACO Code")]
        [DisplayName("IACO Code")]
        [MaxLength(3, ErrorMessage = "Length cannot be more than 3")]
        [StringLength(3)]
        public string IACOCode { get; set; }

        [Required(ErrorMessage = "Enter the Alpha 2 Code")]
        [DisplayName("Alpha 2 Code")]
        [MaxLength(2, ErrorMessage = "Length cannot be more than 2")]
        [StringLength(2)]
        public string Alpha2Code { get; set; }

        [Required(ErrorMessage = "Enter the Alpha 3 Code")]
        [DisplayName("Alpha 3 Code")]
        [MaxLength(3, ErrorMessage = "Length cannot be more than 3")]
        [StringLength(3)]
        public string Alpha3Code { get; set; }
        [DisplayName("Region")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string Region { get; set; }
        [DisplayName("Sub Region")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string subRegion { get; set; }
        [DisplayName("Region Code")]

        public int? RegionCode { get; set; }
        [DisplayName("Sub Region Code")]

        public int? subRegionCode { get; set; }

        [DisplayName("Dial Code")]
        [MaxLength(6, ErrorMessage = "Length cannot be more than 6")]
        [StringLength(6)]
        public string DailCode { get; set; }

        

    }
}
