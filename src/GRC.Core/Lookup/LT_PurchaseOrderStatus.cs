using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_PurchaseOrderStatus : BaseEntity
    {


        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderStatusEn { get; set; }

        [StringLength(50)]
        public string OrderStatusAr { get; set; }

      
       
    }
}
