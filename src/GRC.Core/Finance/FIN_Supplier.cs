using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_Supplier : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Company is required")]
        [Display(Name = "Company")]
        public int? LF_CompanyID { get; set; }


      


        [DisplayName("Supplier Group Type")]
        public int? LF_SupplierGroupTypeID { get; set; }


        [DisplayName("Payment Term")]
        public int? LF_PaymentTermID { get; set; }

        [DisplayName("Tax")]
        public int? LF_TaxID { get; set; }

        [DisplayName("CPR or CR")]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "CPR cannot be longer or Less than 9 characters.")]
        public string CPR_CR { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [StringLength(30)]
        [Display(Name = "Supplier Code")]
        public string SupplierCode { get; set; }

        [Required(ErrorMessage = "Supplier Name is required")]
        //[RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Supplier name must be combination of letters and numbers only.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Supplier Name cannot be longer than 100 and less than 3 characters.")]
        [Display(Name = "Supplier Name  English")]
        public string SupplierNameEn { get; set; }



        //[RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Supplier name must be combination of letters and numbers only.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Supplier Name cannot be longer than 100 and less than 3 characters.")]
        [Display(Name = "Supplier Name  Arabic")]
        public string SupplierNameAr { get; set; }


        [DisplayName("Supplier Person")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string SupplierPerson { get; set; }




        [StringLength(100)]
        [Display(Name = "Full Address")]
        public string SupplierAddress { get; set; }


        [StringLength(50)]
        [Display(Name = "(Flat/Villa/Shop/Store) NO.")]
        public string Unit_Address { get; set; }

        [StringLength(50)]
        [Display(Name = "(Building/Complex/Compound) NO.")]
        public string Building { get; set; }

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

        [StringLength(75)]
        [Display(Name = "Post office Box")]
        public string POB { get; set; }


        [StringLength(100, MinimumLength = 3, ErrorMessage = "Primary Contact Person cannot be longer than 100 and less than 3 characters.")]
        [Display(Name = "Primary Contact Person")]
        public string ContactPerson_P { get; set; }

        [StringLength(100, MinimumLength = 3, ErrorMessage = "Secondary Contact Person cannot be longer than 100 and less than 3 characters.")]
        [Display(Name = "Secondary Contact Person")]
        public string ContactPerson_S { get; set; }

        [StringLength(15, MinimumLength = 8, ErrorMessage = "Primary Telephone cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Primary Telephone")]
        public string ContactTel_P { get; set; }

        [StringLength(15, MinimumLength = 8, ErrorMessage = "Secondary Telephone cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Secondary Telephone")]
        public string ContactTel_S { get; set; }

        [StringLength(15, MinimumLength = 8, ErrorMessage = "Primary Fax Telephone cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Primary Fax Telephone")]
        public string ContactFax_P { get; set; }

        [StringLength(15, MinimumLength = 8, ErrorMessage = "Secondary Fax Telephone cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Secondary Fax Telephone")]
        public string ContactFax_S { get; set; }

        [StringLength(15, MinimumLength = 8, ErrorMessage = "Primary Mobile cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Primary Mobile")]
        public string ContactMobil_P { get; set; }

        [StringLength(15, MinimumLength = 8, ErrorMessage = "Secondary Mobile cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Secondary Mobile")]
        public string ContactMobil_S { get; set; }


        [StringLength(75, MinimumLength = 3, ErrorMessage = "Primary Email cannot be longer than 75 and less than 3 characters.")]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Email Format is wrong")]
        [DisplayName("Primary Email")]
        public string ContactEmail_P { get; set; }

        [StringLength(75, MinimumLength = 3, ErrorMessage = "Secondary Email cannot be longer than 75 and less than 3 characters.")]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Email Format is wrong")]
        [DisplayName("Secondary Email")]
        public string ContactEmail_S { get; set; }

        [Url]
        [StringLength(75)]
        [Display(Name = "web Site")]
        public string WebSite { get; set; }

        [DisplayName("Migration Supplier Code")]
        [MaxLength(30, ErrorMessage = "Length cannot be more than 30")]
        [StringLength(30)]
        public string MigrateSupplierCode { get; set; }

        [DisplayName("Supplier Note")]
        [MaxLength(255, ErrorMessage = "Length cannot be more than 255")]
        [StringLength(255)]
        public string SupplierNote { get; set; }

        [DisplayName("Currency")]
        public int? LF_CurrencyID { get; set; }

        [Display(Name = "Delay Days Limit")]
        [DefaultValue("0")]
        public int? DelayDaysLimit { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Credit Limit")]
        public decimal? CreditLimit { get; set; }

        [Display(Name = "Discount Rate")]
        [DefaultValue("0")]
        public byte? MaxDiscountRate { get; set; }

        

        [NotMapped]
        [ForeignKey("LF_CompanyID")]
        public virtual STR_Company STR_Company { get; set; }


       

        [NotMapped]
        [ForeignKey("LF_SupplierGroupTypeID")]
        public virtual LT_SupplierGroupType LT_SupplierGroupType { get; set; }


        [NotMapped]
        [ForeignKey("LF_PaymentTermID")]
        public virtual LT_PaymentTerm LT_PaymentTerm { get; set; }

        [NotMapped]
        [ForeignKey("LF_TaxID")]
        public virtual LT_Tax LT_Tax { get; set; }

        [NotMapped]
        [ForeignKey("LF_CurrencyID")]
        public virtual LT_Currency LT_Currency { get; set; }



        [NotMapped]
        [ForeignKey("LF_Country_ID")]
        public virtual LT_Country LT_Country { get; set; }


        [NotMapped]
        [ForeignKey("LT_GovernorateID")]
        public virtual LT_Governorate LT_Governorate { get; set; }

        [NotMapped]
        [ForeignKey("LT_RegionID")]
        public virtual LT_Region LT_Region { get; set; }


        [NotMapped]
        [ForeignKey("LT_AreaNO")]
        public virtual LT_Area LT_Area { get; set; }

        [NotMapped]
        [ForeignKey("LT_RoadNO")]
        public virtual LT_Road LT_Road { get; set; }
    }
}
