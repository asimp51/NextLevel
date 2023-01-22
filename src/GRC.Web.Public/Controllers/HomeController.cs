using Microsoft.AspNetCore.Mvc;
using GRC.Web.Controllers;

namespace GRC.Web.Public.Controllers
{
    public class HomeController : GRCControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }

    public class CareerController : GRCControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }
    public class NewsController : GRCControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }

    public class PartnersController : GRCControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}