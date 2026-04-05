using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.XtraReports.UI;

namespace GRC.MRM.Dtos
{
    public class ReportViewModel
    {
      //  public XtraReport Report { get; set; }
        public List<ReportData> FilterItems { get; set; }
        public List<int> SelectedIds { get; set; }
    }
}
