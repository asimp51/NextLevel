using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_Measurement : BaseEntity
    {

        [Key]
        public int Id { get; set; }

        [StringLength(20)]
        public string MeasurementCode { get; set; }
        [StringLength(50)]
        public string MeasurementType { get; set; }
        [StringLength(50)]
        public string MeasurementEn { get; set; }
        [StringLength(50)]
        public string MeasurementAr { get; set; }


       
    }

}
