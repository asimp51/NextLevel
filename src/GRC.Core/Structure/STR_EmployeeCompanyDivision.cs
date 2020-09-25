using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EMISOS_FMIS.Models.Structure
{
    public partial class STR_EmployeeCompanyDivision
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [Required]
        [StringLength(4)]
        public string EmployeeCode { get; set; }

        [Key]
        [Column(Order = 2)]
        public int LF_CompanyDivisionID { get; set; }
    }
}
