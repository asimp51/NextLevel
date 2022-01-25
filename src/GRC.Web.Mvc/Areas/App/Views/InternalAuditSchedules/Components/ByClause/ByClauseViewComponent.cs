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
            ViewBag.data = null;

            if (Type == 1)
            {
                var data = await _internalAuditSchedulesAppService.GetByClause(auditPlanId);
                ViewBag.data = JsonConvert.SerializeObject(data);
            }
            else
            {
                var data = await _internalAuditSchedulesAppService.GetByOrganizationProcess(auditPlanId);
                ViewBag.data = JsonConvert.SerializeObject(data);

            }
            ViewBag.Type = Type;

            return View();
        }
    }
}
