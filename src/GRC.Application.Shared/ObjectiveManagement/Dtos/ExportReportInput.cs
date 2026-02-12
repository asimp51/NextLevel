using System;
using System.Collections.Generic;

namespace GRC.ObjectiveManagement.Dtos
{
    public class ExportReportInput
    {
        public List<ObjectiveReportItem> Objectives { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class ObjectiveReportItem
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string Department { get; set; }
        public string Responsibility { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Progress { get; set; }
        public List<KeyResultReportItem> KeyResults { get; set; }
    }

    public class KeyResultReportItem
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string StartValue { get; set; }
        public string TargetValue { get; set; }
        public string ActualValue { get; set; }
        public string Metric { get; set; }
        public string Responsibility { get; set; }
        public int Progress { get; set; }
        public DateTime? ToDate { get; set; }
    }
    public class ComprehensiveReportView
    {
        public string Comprehensive { get; set; }
        public string ComprehensiveCheck { get; set; }

    }
}
