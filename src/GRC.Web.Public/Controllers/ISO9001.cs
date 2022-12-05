using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace GRC.Web.Public.Controllers
{
    public class ISO9001 : GRCControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
