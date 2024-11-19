using DevExpress.XtraReports.UI;
using System.Collections.Generic;
using System;

namespace GRC.Web.Areas.App.PredefinedReports
{
    public static class ReportsFactory
    {
        public static Dictionary<string, Func<XtraReport>> Reports = new Dictionary<string, Func<XtraReport>>()
        {
             ["SampleReport"] = () => new PredefinedReports.SampleReport(),
              ["EmployeeReport"] = () => new PredefinedReports.EmployeeReport(),
               ["RiskReport"] = () => new PredefinedReports.RiskReport(),
            ["MeetingReport"] = () => new PredefinedReports.MeetingReport(),
            ["StrategyReport"] = () => new PredefinedReports.StrategyReport(),
            ["AuditReport"] = () => new PredefinedReports.AuditReport(),

        };
    }

}
