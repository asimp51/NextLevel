using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Structure
{
    public partial class STR_CompanyBank : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DisplayName("Company")]
        public int? LF_CompanyID { get; set; }

        [DisplayName("Bank")]
        [Required(ErrorMessage = "Select the Bank")]
        public int LF_BankID { get; set; }


        [Required(ErrorMessage = "Enter the Account No")]
        [DisplayName("Account No")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string AccountNo { get; set; }

        [DisplayName("IBAN")]
        [MaxLength(60, ErrorMessage = "Length cannot be more than 60")]
        [StringLength(60)]
        public string IBAN { get; set; }

        [DisplayName("Bank Account Type")]
        public int? LF_BankAccountTypeID { get; set; }

        [DisplayName("Currency")]
        [Required(ErrorMessage = "Select the Currnecy")]
        public int LF_CurrencyID { get; set; }

        [DisplayName("Address")]
        [MaxLength(200, ErrorMessage = "Length cannot be more than 200")]
        [StringLength(200)]
        public string Address { get; set; }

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

        [MaxLength(200, ErrorMessage = "Length cannot be more than 200")]
        [StringLength(200)]
        public string Note { get; set; }






       // [NotMapped]
        [ForeignKey("LF_CompanyID")]
        public virtual STR_Company STR_Company { get; set; }

        [NotMapped]
        [ForeignKey("LF_BankID")]
        public virtual LT_Bank LT_Bank { get; set; }

        [NotMapped]
        [ForeignKey("LF_BankAccountTypeID")]
        public virtual LT_BankAccountType LT_BankAccountType { get; set; }


        [NotMapped]
        [ForeignKey("LF_CurrencyID")]
        public virtual LT_Currency LT_Currency { get; set; }









    }
}
