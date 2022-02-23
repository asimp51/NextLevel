using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Layout;
using GRC.Web.Session;
using GRC.Web.Views;

namespace GRC.Web.Areas.App.Views.Shared.Components.SyncfusionStyle
{
    public class SyncfusionStyleViewComponent : GRCViewComponent
    {
 
            public IViewComponentResult Invoke()
            {
                return View("~/Components/Syncfusion/Style/Default.cshtml");
            }
      
    }
}
