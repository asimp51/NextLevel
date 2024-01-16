using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models
{
    public class ReportDesignerModel
    {
        public Dictionary<string, object> DataSources { get; set; }
    }

    public class ReportModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
    }
}
