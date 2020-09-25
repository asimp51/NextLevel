using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Finance;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Structure
{
    public partial class STR_CompanyMappingAccount : BaseEntity
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [DisplayName("Company")]
        [Required(ErrorMessage = "Company is Required")]
        public int LF_CompanyID { get; set; }

        [DisplayName("Mapping Account Term")]
        [Required(ErrorMessage = "Mapping Account Required")]
        public int LF_MappingAccountTermID { get; set; }

        [Required(ErrorMessage = "Enter the Mapping Account Name")]
        [DisplayName("Mapping Account En")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string MappingAccountEn { get; set; }

        [DisplayName("Mapping Account Ar")]
        [MaxLength(50, ErrorMessage = "Length cannot be more than 50")]
        [StringLength(50)]
        public string MappingAccountAr { get; set; }

        [DisplayName("Account ID")]
        public int? LF_AccountID { get; set; }

        [StringLength(30)]
        [DisplayName("Account Code")]
        public string LF_AccountCode { get; set; }




     //   [NotMapped]
        [ForeignKey("LF_CompanyID")]
        public virtual STR_Company STR_Company { get; set; }

        [NotMapped]
        [ForeignKey("LF_MappingAccountTermID")]
        public virtual LT_MappingAccountTerm LT_MappingAccountTerm { get; set; }

        [NotMapped]
        [ForeignKey("LF_AccountID")]
        public virtual FIN_ChartOfAccount FIN_ChartOfAccount { get; set; }


        [NotMapped]
        [ForeignKey("LF_AccountCode")]
        public virtual FIN_ChartOfAccount FIN_ChartOfAccount1 { get; set; }


    }
}
