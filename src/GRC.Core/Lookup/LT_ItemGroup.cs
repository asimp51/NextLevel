using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_ItemGroup : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [DisplayName("Company Division")]
        [Index("IX_CompanyDivisionANDGroupCode", 1, IsUnique = true)]
        public int? LF_CompanyDivisionID { get; set; }

        [Required]
        [StringLength(50)]
        [Index("IX_CompanyDivisionANDGroupCode", 2, IsUnique = true)]
        public string GroupCode { get; set; }

        [StringLength(100)]
        public string GroupEn { get; set; }

        [StringLength(100)]
        public string GroupAr { get; set; }

        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }



    }
}
