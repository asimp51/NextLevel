using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Lookup;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.POS
{
    public partial class POS_SalesTaxes 
    {
        public int ID { get; set; }

        [Index(IsUnique = false)]
        [Required]
        [StringLength(30)]
        public string LF_RefSaleNO { get; set; }

        public int? LF_CompanyDivisionID { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; }


        public int? LF_TaxID { get; set; }

        [StringLength(30)]
        public string ItemVariantCode { get; set; }

        [DefaultValue("0")]
        public decimal QtySold { get; set; }

        [DefaultValue("0")]
        public decimal UnitSaleAmnt { get; set; }

        [DefaultValue("0")]
        public decimal? TaxRate { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal? TaxValue { get; set; }






        [NotMapped]
        [ForeignKey("LF_TaxID")]
        public virtual LT_Tax LT_Tax { get; set; }





        [NotMapped]
        [ForeignKey("LF_SalesRefNO")]
        public virtual POS_SalesHeader POS_SalesHeader { get; set; }

        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }
    }
}
