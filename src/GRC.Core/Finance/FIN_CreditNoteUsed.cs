using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EMISOS_FMIS.Models.Structure;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_CreditNoteUsed 
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column(Order = 2)]
        public int ID { get; set; }


        [StringLength(30)]
        public string LF_RefDocumentNO { get; set; }


        [StringLength(30)]
        public string LF_RefCreditNoteNO { get; set; }




        public int LF_CompanyDivisionID { get; set; }


        public DateTime TransactionDate { get; set; }


        [StringLength(30)]
        public string CustomerCode { get; set; }



        public decimal UsedAmnt { get; set; }


        [NotMapped]
        [ForeignKey("LF_CompanyDivisionID")]
        public virtual STR_CompanyDivision STR_CompanyDivision { get; set; }

        [NotMapped]
        [ForeignKey("LF_RefCreditNoteNO")]
        public virtual FIN_CreditNoteHeader FIN_CreditNoteHeader { get; set; }


    }
}
