using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_TemplateAccountClasses : BaseEntity
    {
        public int Id { get; set; }

        [Display(Name = "Templete")]
        public int LF_TempleteID { get; set; }

        [DefaultValue("0")]
        public bool? Assets { get; set; }

        [DefaultValue("0")]
        public bool? Liabilities { get; set; }

        [DefaultValue("0")]
        public bool? Equity { get; set; }
        [DefaultValue("0")]
        public bool? Equity_Liabilities { get; set; }

        [DefaultValue("0")]
        public bool? Revenues { get; set; }
        [DefaultValue("0")]
        public bool? Expenses { get; set; }

        [NotMapped]
        [ForeignKey("LF_TempleteID")]
        public virtual LT_Templete LT_Templete { get; set; }
    }
}
