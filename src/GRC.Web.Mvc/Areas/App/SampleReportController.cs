using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace GRC.Web.Areas.App
{
    [Area("App")]
    public class SampleReportController : GRCControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
