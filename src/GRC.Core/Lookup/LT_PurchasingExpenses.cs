using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_PurchasingExpenses : BaseEntity
    {


        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ExpenseEn { get; set; }

        [StringLength(100)]
        public string ExpenseAr { get; set; }

    
    }
}
