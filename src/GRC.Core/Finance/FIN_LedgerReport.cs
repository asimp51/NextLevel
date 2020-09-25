using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using System;
namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_LedgerReport : BaseEntity
    {

        public long rownumber { get; set; }         
        public string refNo { get; set; }
        public string divisionName { get; set; }
        public string AccountCode { get; set; }
        public string Description { get; set; }
        public string DocNumber { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
        public string AccountType { get; set; }
        public DateTime ddate { get; set; }

    }
}
