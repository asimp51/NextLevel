using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditType
{
    public class ProjectListingViewComponent : GRCViewComponent
    {
      

        public async Task<IViewComponentResult> InvokeAsync(int AuditType,CreateOrEditInternalAuditScheduleViewModel Data)
        {

            ViewBag.AuditType = AuditType;
            return View(Data);
        }
    }
}
