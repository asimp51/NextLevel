using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.POS
{
    public partial class POS_TrialReturnHeader : BaseEntity
    {
        [Key]
        [StringLength(30)]
        public string RefTrialReturnNO { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int LF_CompanyDivisionID { get; set; }


        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; }

        [Required]
        [StringLength(30)]
        public string CustomerCode { get; set; }

        [Required]
        [StringLength(30)]
        public string LF_RefTrialNO { get; set; }

        
        
        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }

        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }


        [NotMapped]
        [ForeignKey("LF_RefTrialNO")]
        public virtual POS_TrialHeader POS_TrialHeader { get; set; }
    }
}
