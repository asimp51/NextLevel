using DevExpress.DataAccess.ObjectBinding;
using System;
using System.ComponentModel;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("KPI Performance")]
    [HighlightedClass]
    public class KPIDataSource
    {
        public int Id { get; set; }
        public string KPIName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Department { get; set; }
        public string Frequency { get; set; }
        public string Metric { get; set; }
        public string AssignedTo { get; set; }
        public decimal? ActualValue { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? StartValue { get; set; }
        public decimal? Percentage { get; set; }
        public string RAGStatus { get; set; }
        public string Direction { get; set; }
        public string Status { get; set; }
        public DateTime? LastUpdated { get; set; }
        public DateTime? CreationDate { get; set; }
    }
}
