using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_ChartOfAccount :BaseEntity
    {

        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "Company is required")]
        [Display(Name = "Company")]
        public int LF_CompanyID { get; set; }

        [Required(ErrorMessage = "Templete is required")]
        [Display(Name = "Templete")]
        public int LF_TempleteID { get; set; }

        [Required(ErrorMessage = "Account Code is required")]
        [Index("AccountCodeIndex", IsUnique = true)]
        [StringLength(30, MinimumLength = 6, ErrorMessage = "Account Code cannot be longer than 30 Char /Less than 6 characters.")]
        [Display(Name = "Code")]
        public string AccountCode { get; set; }

        [StringLength(30, MinimumLength = 6, ErrorMessage = "Parent Account Code cannot be longer than 30 Char /Less than 6 characters.")]
        [Display(Name = "Parent Code")]
        public string ParentAccountCode { get; set; }

        [Required(ErrorMessage = "Account Description is required")]
        [StringLength(75, MinimumLength = 3, ErrorMessage = "Account Description cannot be longer than 75 and less than 3 characters.")]
        [Display(Name = "Account Description English")]
        public string AccountNameEn { get; set; }

        [StringLength(75, MinimumLength = 3, ErrorMessage = "Account Description cannot be longer than 75 and less than 3 characters.")]
        [Display(Name = "Account Description Arabic")]
        public string AccountNameAr { get; set; }

        public int? SortOrder { get; set; }

        [Display(Name = "Account Class")]
        public int LF_AccountClass { get; set; }

        [Display(Name = "Account Type")]
        
        public int LF_AccountType { get; set; }

        [Display(Name = "Bank Referance")]
        public int? LF_CompanyBankID { get; set; }

        [StringLength(6)]
        [Display(Name = "Company Account Code")]
        public string MigrateAccountCode { get; set; }
        
        [DefaultValue("1")]
        public bool?  isTransaction  { get; set; }

        [DefaultValue("0")]
        public bool? isItemCollection { get; set; }




        [NotMapped]
        [ForeignKey("LF_CompanyID")]
        public virtual STR_Company STR_Company { get; set; }

        [NotMapped]
        [ForeignKey("LF_AccountClass")]
        public virtual LT_AccountClass LT_AccountClass { get; set; }


        [NotMapped]
        [ForeignKey("LF_AccountType")]
        public virtual LT_AccountType LT_AccountType { get; set; }


        [NotMapped]
        [ForeignKey("LF_TempleteID")]
        public virtual LT_Templete LT_Templete { get; set; }


        [NotMapped]
        [ForeignKey("LF_CompanyBankID")]
        public virtual STR_CompanyBank STR_CompanyBank { get; set; }
        
    }
}
