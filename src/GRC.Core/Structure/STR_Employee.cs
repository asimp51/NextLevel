using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Structure
{
   
    public partial class STR_Employee
    {


       
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DisplayName("Company Division")]
        public int? LF_CompanyDivisionID { get; set; }

        
        //[StringLength(4)]
        [Key]
        [Required(ErrorMessage = "EmployeeCode is Required")]
        [DisplayName("Employee Code")]
        public string EmployeeCode { get; set; }

        //[StringLength(9, MinimumLength = 9, ErrorMessage = "CPR cannot be longer or Less than 9 characters.")]
        [DisplayName("Employee CPR")]
        public string EmployeeCPR { get; set; }

        [Required(ErrorMessage = "Employee Name is required")]
     //   [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Employee name must be combination of letters and numbers only.")]
        //[StringLength(100, MinimumLength = 3, ErrorMessage = "Employee Name cannot be longer than 100 and less than 3 characters.")]
        [Display(Name = "Employee Name.English")]
        public string EmployeeNameEn { get; set; }

      //  [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Employee name must be combination of letters and numbers only.")]
        //[StringLength(100, MinimumLength = 3, ErrorMessage = "Employee Name cannot be longer than 100 and less than 3 characters.")]
        [Display(Name = "Employee Name.Arabic")]
        public string EmployeeNameAr { get; set; }

        
        [DisplayName("Employee Email")]
        //[StringLength(75, MinimumLength = 3, ErrorMessage = "Primary Email cannot be longer than 75 and less than 3 characters.")]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Email Format is wrong")]
        public string EmployeeEmail { get; set; }

        [StringLength(100)]
        [DisplayName("Employee Job Title.English")]
        public string JobTitleEn { get; set; }

        [StringLength(100)]
        [DisplayName("Employee Job Title.Arabic")]
        public string JobTitleAr { get; set; }

        [StringLength(6)]
        [DisplayName("Gender")]
        public string Gender { get; set; }

        [StringLength(15)]
        [Display(Name = "(Flat/Villa/Shop/Store) NO.")]
        public string Unit_Address { get; set; }

        [StringLength(25)]
        [Display(Name = "(Building/Complex/Compound) NO.")]
        public string Building { get; set; }

        [StringLength(100)]
        [Display(Name = "Full Address")]
        public string FullAddress { get; set; }

        [DisplayName("Country")]
        public int? LF_Country_ID { get; set; }

        [Display(Name = "Governorate/Province")]
        public int? LF_Governorate_ID { get; set; }

        [Display(Name = "Region/City")]
        public int? LF_Region_ID { get; set; }

        [Display(Name = "Area/Block")]
        public int? LF_Area_ID { get; set; }

        [Display(Name = "Road/Street/Avenu")]
        public int? LF_Road_ID { get; set; }


        [StringLength(75)]
        [Display(Name = "Post office Box")]
        public string POB { get; set; }

        //[StringLength(15, MinimumLength = 8, ErrorMessage = "Primary Telephone cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Primary Telephone")]
        public string Tel_P { get; set; }

        //[StringLength(15, MinimumLength = 8, ErrorMessage = "Secondary Telephone cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Secondary Telephone")]
        public string Tel_S { get; set; }

        //[StringLength(15, MinimumLength = 8, ErrorMessage = "Primary Fax cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Primary Fax")]
        public string Fax_P { get; set; }

        //[StringLength(15, MinimumLength = 8, ErrorMessage = "Secondary Fax cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Secondary Fax")]
        public string Fax_S { get; set; }

        //[StringLength(15, MinimumLength = 8, ErrorMessage = "Primary Mobile cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Primary Mobile")]
        public string Mobil_P { get; set; }

        //[StringLength(15, MinimumLength = 8, ErrorMessage = "Secondary Mobile cannot be longer than 15 and less than 8 characters.")]
        [Display(Name = "Secondary Mobile")]
        public string Mobil_S { get; set; }



      //  [Url]
        [StringLength(75)]
        [Display(Name = "web Site")]
        public string WebSite { get; set; }

        [Display(Name = "Employee Photo")]
        public int? LF_EmployeePhotoAttachment_ID { get; set; }


        [StringLength(15)]
        [DisplayName("POS Password")]
        public string PosPassword { get; set; }

        //[Display(Name = "User ID")]
        //[Column(TypeName = "NVARCHAR")]
        //[StringLength(128)]
        //public string  UserId { get; set; }



        //    [NotMapped]
        public virtual ApplicationUser UserId { get; set; }

        
    //    [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

       
        [NotMapped]
        [ForeignKey("LF_Country_ID")]
        public virtual LT_Country LT_Country { get; set; }

        [NotMapped]
        [ForeignKey("LF_Governorate_ID")]
        public virtual LT_Governorate LT_Governorate { get; set; }

        [NotMapped]
        [ForeignKey("LF_Region_ID")]
        public virtual LT_Region LT_Region { get; set; }

        [NotMapped]
        [ForeignKey("LF_Area_ID")]
        public virtual LT_Area LT_Area { get; set; }

        [NotMapped]
        [ForeignKey("LF_Road_ID")]
        public virtual LT_Road LT_Roads { get; set; }

     [NotMapped]
        [ForeignKey("LF_EmployeePhotoAttachment_ID")]
        public virtual STR_Attachment EmployeePhotoAttachment { get; set; }






    }
}
