using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_StockTransferHeader : BaseEntity
    {

        
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key]
        [StringLength(30)]
        public string TransferRefNO { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ? TransferDate { get; set; }

        public int? LF_SourceCompanyDivisionID { get; set; }

        public int? LF_TargetComapnyDivisionID { get; set; }

        [StringLength(255)]
        public string TransferNotes { get; set; }

        [StringLength(50)]
        public string RequestedBy { get; set; }

        public DateTime? RequestDate { get; set; }

        [StringLength(30)]
        public string RequestDocumentNO { get; set; }


        [DefaultValue("0")]
        public bool isPosted { get; set; }

        [StringLength(50)]
        public string PostedBy { get; set; }

        public DateTime? PostedOn { get; set; }


        [NotMapped]
        [ForeignKey("LF_SourceCompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

        [NotMapped]
        [ForeignKey("LF_TargetComapnyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision1 { get; set; }
       
    }
}
