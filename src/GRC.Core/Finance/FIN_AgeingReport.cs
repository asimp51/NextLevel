using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using System;

namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_AgeingReport : BaseEntity
    {

        public long rownumber { get; set; }
        public string refNo { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
        public string  divisionName { get; set; }

        public string Name { get; set; }

        public DateTime ddate { get; set; }

    }

    public partial class FIN_AgeingSummary : BaseEntity
    {
        public long rownumber { get; set; }

        public string divisionName { get; set; }
        public string Name { get; set; }

        public string AcName { get; set; }

        public decimal _30Days { get; set; }

        public decimal _60Days { get; set; }

        public decimal _90Days { get; set; }
        public decimal _120Days { get; set; }
        public DateTime ddate { get; set; }
    }
}