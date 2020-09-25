using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using System;
namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_TrialBalance : BaseEntity
    {
        public long rownumber { get; set; }
        public string code { get; set; }
        public string divisionName { get; set; }
        public string name { get; set; }
        public decimal debit { get; set; }
        public decimal credit { get; set; }
        public decimal balance { get; set; }
    }
}
