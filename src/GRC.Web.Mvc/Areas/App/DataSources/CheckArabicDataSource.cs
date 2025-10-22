using DevExpress.DataAccess.ObjectBinding;
using System.ComponentModel;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("CheckArabic")]
    [HighlightedClass]
    public class CheckArabicDataSource
    {
        public string araDisplayName { get; set; }
        public string araName { get; set; }
        public string araDisplay { get; set; }
    }
}
