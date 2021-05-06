using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class TaskManagementController : GRCControllerBase
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
