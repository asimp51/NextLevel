using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using System;
namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_BalanceSheetGeneral : BaseEntity
    {
        public long rownumber { get; set; }
        public string AccountCode { get; set; }
        public string AcName { get; set; }
        public string divisionName { get; set; }
        public decimal runningBalance { get; set; }
        public int LF_AccountClass { get; set; }
        public int LF_AccountType { get; set; }
    }
    public partial class FIN_BalanceSheetGeneralSummary : BaseEntity
    {       
        public string AcName { get; set; }
        public decimal runningBalance { get; set; }        
    }
}
