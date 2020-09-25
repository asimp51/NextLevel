using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_ChartOfAccountLine
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_CompanyDivisionID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(30)]
        public string AccountCode { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Openning Balance-Debit")]
        public decimal? OpenBalanceDebit { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Openning Balance-Credit")]
        public decimal? OpenBalanceCredit { get; set; }


        [Column(TypeName = "numeric")]
        [Display(Name = "Openning Balance-Total")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? OpenBalance { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Current Balance-Debit")]
        public decimal? CurrentBalanceDebit { get; set; }

        [Column(TypeName = "numeric")]
        [DefaultValue("0")]
        [Display(Name = "Current Balance-Credit")]
        public decimal? CurrentBalanceCredit { get; set; }



        [Column(TypeName = "numeric")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Display(Name = "Current Balance-Total")]
        public decimal? CurrentBalance { get; set; }


        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }
    }
}
