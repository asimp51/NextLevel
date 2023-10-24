using GRC.KPIManagement.Dtos;
using System;
using System.Collections.Generic;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;

namespace GRC.Web.Areas.App.Models.KPIs
{
    public class KPIViewModel : GetKPIForViewDto
    {

    }

    public class KPIDataViewModel
    {
        public DateTime? entryDate { get; set; }
        public string[] entryDates { get; set; }

        public string[] dateClasess { get; set; }
        public List<KPIDto> Entries { get; set; }
        public List<KPIEntryDto> KPIEntries { get; set; }


        public string[] dateLabel { get; set; }
        public int? financialYear { get; set; }
        public int? startOfWeek { get; set; }

        public string frequency { get; set; }
        public List<KPIOrganizationUnitLookupTableDto> categories { get; set; }
    }


    public class KPIChartViewModel
    {
        public List<string> Categories { get; set; }
        public string ChartType { get; set; }
        public string Name { get; set; }
        public List<DateTime> FirstDate { get; set; }
        public List<DateTime> SecondDate { get; set; }

        public bool IsTarget { get; set; }
        public bool IsTarget1 { get; set; }

        public bool IsAverage { get; set; }
        public bool IsAverage1 { get; set; }

        public List<Serie1> Series{ get; set; }

}

}