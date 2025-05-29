using Abp.Domain.Repositories;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.QMS.InternalAudit.Question;
using DocumentFormat.OpenXml.Office2010.Excel;
using OpenXmlPowerTools;

namespace GRC.Web.Areas.App.Views.InternalAuditPlans.Components.ChecklistProgress
{
    public class ChecklistProgressViewComponent : GRCViewComponent
    {
        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;

        public ChecklistProgressViewComponent(IInternalAuditPlansAppService internalAuditPlansAppService)
        {
            _internalAuditPlansAppService = internalAuditPlansAppService;
        }


        public async Task<IViewComponentResult> InvokeAsync(int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool isProcess, bool isOverall, int? OrganizationProcessId)
        {
            var ChecklistProgress = await _internalAuditPlansAppService.ChecklistProgress(ChecklistSubClauseId, InternalAuditPlanChecklistId, isProcess, isOverall, OrganizationProcessId);
            ViewBag.CLQ = ChecklistProgress.CLQ;
            ViewBag.AQ = ChecklistProgress.AQ;
            ViewBag.Overall = ChecklistProgress.IsOverall;

            return View();
            

        }
    }

  
}
