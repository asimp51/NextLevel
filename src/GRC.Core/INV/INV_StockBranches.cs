using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.INV
{
    public partial class INV_StockBranches : BaseEntity
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LF_CompanyDivisionID { get; set; }

        public int LF_SourceCompanyDivisionID { get; set; }


        [Key]
        [Column(Order = 1)]
        [StringLength(30)]
        public string ItemVariantCode { get; set; }

        [DefaultValue("0")]
        public decimal ?OpenQty { get; set; }

        [DefaultValue("0")]
        public decimal? QtyOnHand { get; set; }

        [DefaultValue("0")]
        public decimal? InitialSellingPrice { get; set; }

        [DefaultValue("0")]
        public decimal? CurrentSellingPrice { get; set; }


        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

        [NotMapped]
        [ForeignKey("ItemVariantCode")]
        public virtual INV_StockMain INV_StockMain { get; set; }

       
    }
}
