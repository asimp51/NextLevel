using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Views.DocumentManagements.Components
{
    public class UploadSelectionViewComponent : GRCViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string selectUpload="")
        {


            return View();//Task.FromResult(View(model) as IViewComponentResult);
        }
    }
}
