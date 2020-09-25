using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;

namespace EMISOS_FMIS.Models.Lookup
{
    public partial class LT_FashionSeason : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [StringLength(20)]
        public string SeasonCode { get; set; }
        [StringLength(50)]
        public string SeasonName { get; set; }

        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? StartDate { get; set; }

        [DefaultValue("getdate()")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? EndDate { get; set; }

       
       
    }
}
