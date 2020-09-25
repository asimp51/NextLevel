using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Structure
{
    public partial class STR_ReportOrientation : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DisplayName("Company")]
        [Required(ErrorMessage = "Company is Required")]
        public int LF_CompanyDivisionID { get; set; }

        [StringLength(10)]
        public string ReportOrientation { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LogoHeight { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LogoWidth { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LogoTopMargin { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? LogoLeftMargin { get; set; }






        [NotMapped]
        //  [ForeignKey("LF_CompanyDivisionID ")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }


    }
}
