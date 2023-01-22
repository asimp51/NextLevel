using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace GRC.Web.Public.Controllers
{
    public class ServiceController : GRCControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ManagementSystemCertification()
        {
            return View();
        }
    }


    public class ManagementSystemCertificationController : GRCControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }

        public IActionResult ISO9001()
        {
            return View();
        }
        public IActionResult ISO14001()
        {
            return View();
        }
        public IActionResult ISO45001()
        {
            return View();
        }
        public IActionResult ISO13485()
        {
            return View();
        }
        public IActionResult ISO21001()
        {
            return View();
        }
        public IActionResult ISO22000()
        {
            return View();
        }
        public IActionResult ISO22301()
        {
            return View();
        }
        public IActionResult ISO22716()
        {
            return View();
        }
        public IActionResult ISO27001()
        {
            return View();
        }
        public IActionResult ISO37001()
        {
            return View();
        }
        public IActionResult ISO50001()
        {
            return View();
        }
        public IActionResult ISO55001()
        {
            return View();
        }
    }


    public class CybersecurityController : GRCControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }

       
    }

}
