using DevExpress.Utils;
using DevExpress.XtraReports.UI;
using System.Drawing;

namespace GRC.Web.Areas.App.Controllers
{
    public class xrLabel11 : XRControl
    {
        public PointFloat LocationF { get; set; }
        public SizeF SizeF { get; set; }
        public string HtmlString { get; set; }
        public bool AllowHtmlString { get; set; }
        public Font Font { get; set; }
    }
}