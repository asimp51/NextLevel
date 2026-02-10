using GRC.KPIManagement.Dtos;
using System;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.KPIs
{
    public class ChartTestViewModel
    {
        public List<KPIOrganizationUnitLookupTableDto> KPIList { get; set; }

        public DateTime DefaultStartDate { get; set; }

        public DateTime DefaultEndDate { get; set; }
    }
}
