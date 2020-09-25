using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_TempleteAccount : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [DisplayName("Template")]
        public int LF_TempleteID { get; set; }

        [Required(ErrorMessage = "Enter the Account Code")]
        [DisplayName("Account Code")]
        [MaxLength(6, ErrorMessage = "Length cannot be more than 6")]
        [StringLength(30)]
        public string AccountCode { get; set; }

        [DisplayName("Parent Account Code")]
        [MaxLength(6, ErrorMessage = "Length cannot be more than 6")]
        [StringLength(30)]
        public string ParentAccountCode { get; set; }

        [Required(ErrorMessage = "Enter the Account Name")]
        [DisplayName("Account Name En")]
        [MaxLength(150, ErrorMessage = "Length cannot be more than 150")]
        [StringLength(150)]
        public string AccountNameEn { get; set; }

        [DisplayName("Account Name Ar")]
        [MaxLength(150, ErrorMessage = "Length cannot be more than 150")]
        [StringLength(150)]
        public string AccountNameAr { get; set; }

        [DisplayName("Sort Order")]
        public int? SortOrder { get; set; }

        [DisplayName("Account Class")]
        [Required(ErrorMessage = "Please Select Account Class")]
        public int LF_AccountClass { get; set; }

        [DisplayName("Account Type")]
        [Required(ErrorMessage ="Please Select Account Type")]
        public int LF_AccountType { get; set; }

        [DisplayName("Migration Code")]
        [MaxLength(6, ErrorMessage = "Length cannot be more than 6")]
        [StringLength(6)]
        public string MigrateAccountCode { get; set; }


        [NotMapped]
        [ForeignKey("LF_AccountClass")]
        public virtual LT_AccountClass LT_AccountClass { get; set; }

        [NotMapped]
        [ForeignKey("LF_AccountType")]
        public virtual LT_AccountType LT_AccountType { get; set; }

        [NotMapped]
        [ForeignKey("LF_TempleteID")]
        public virtual LT_Templete LT_Templete { get; set; }

        
    }
}
