using Microsoft.AspNetCore.Mvc;
using GRC.Web.Controllers;

namespace GRC.Web.Public.Controllers
{
    public class AboutController : GRCControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult OurCOIPolicy()
        {
            return View();
        }
        public ActionResult OurTeam()
        {
            return View();
        }
    }

    public class ContactUsController : GRCControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}