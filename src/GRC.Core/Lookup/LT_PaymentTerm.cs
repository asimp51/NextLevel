using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_PaymentTerm : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        public string Description { get; set; }
        [DisplayName("Due After Days")]

        [DefaultValue("0")]
        public int? DueAfterDays { get; set; }

        [DefaultValue("0")]
        public decimal? Discount { get; set; }

        
    }
}
