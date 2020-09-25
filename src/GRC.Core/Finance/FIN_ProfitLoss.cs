using System.ComponentModel.DataAnnotations;
using EMISOS_FMIS.Models.BaseClasses;
using EMISOS_FMIS.Models.Lookup;
using System;
namespace EMISOS_FMIS.Models.Finance
{
    public partial class FIN_ProfitLoss : BaseEntity
    {
        public long rownumber { get; set; }

        public string AccountName { get; set; }
        public string DivisionNameEn { get; set; }

        public int LF_CompanyDivisionID { get; set; }
        public string Code { get; set; }


        public decimal MonthTotalCurr { get; set; }
        public decimal MonthPercentCurr { get; set; }
        public decimal YearTotalCurr { get; set; }
        public decimal YearPercentCurr { get; set; }

        public decimal MonthTotalPrev { get; set; }
        public decimal MonthPercentPrev { get; set; }
        public decimal YearTotalPrev { get; set; }
        public decimal YearPercentPrev { get; set; }


    }
}
