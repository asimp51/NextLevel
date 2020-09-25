using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_FinancialYear : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [DisplayName("Company")]
        public int LF_CompanyID { get; set; }


        [Required(ErrorMessage = "Enter the Fiscal Year Code")]
        [DisplayName("Fiscal Year Code")]
        [MaxLength(10, ErrorMessage = "Length cannot be more than 10")]
        [StringLength(10)]
        public string FiscalYearCode { get; set; }

        [Required(ErrorMessage = "Enter the Fiscal Year Name")]
        [DisplayName("Fiscal Year Name")]
        [MaxLength(100, ErrorMessage = "Length cannot be more than 100")]
        [StringLength(100)]
        public string FiscalYearName { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EndDate { get; set; }

        [DefaultValue("0")]
        public bool? isCurrent { get; set; }

        [DefaultValue("0")]
        public bool? isPrevious { get; set; }

        [NotMapped]
        [ForeignKey("LF_CompanyID")]
        public virtual STR_Company STR_Company { get; set; }
    }
}
