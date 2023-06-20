using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using ChartJSCore.Models;
using GRC.InternalAudit;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GRC.Web.Areas.App.Controllers.InternalAuditPlansController;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.ByClause
{
    public class ByClauseViewComponent : GRCViewComponent
    {

        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;

        public ByClauseViewComponent(IInternalAuditSchedulesAppService internalAuditSchedulesAppService)
        {
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId, int Type)
        {
            Chart chart = new Chart();
            ViewBag.PCAuditCount = null;
            ViewBag.PCAuditCountField = null;

            if (Type == 1)
            {
                List<dynamic> data  = await _internalAuditSchedulesAppService.GetByClause(auditPlanId);
                ViewBag.PCAuditCountField = JsonConvert.SerializeObject(data.Select(c => c.Finding).ToArray());
                ViewBag.PCAuditCount = JsonConvert.SerializeObject(data.Select(c => c.Percentage).ToArray());
            }
            else
            {
                List<dynamic> data  = await _internalAuditSchedulesAppService.GetByOrganizationProcess(auditPlanId);
                ViewBag.PCAuditCountField = JsonConvert.SerializeObject(data.Select(c => c.Finding).ToArray());
                ViewBag.PCAuditCount = JsonConvert.SerializeObject(data.Select(c => c.Percentage).ToArray());
            }
            ViewBag.Type = Type;

            return View();
        }
    }
}
