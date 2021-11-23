using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.MRM;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.AppComments
{
    public class SendNotificationViewComponent : GRCViewComponent
    {
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;

        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;

        public SendNotificationViewComponent(IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRepository<InternalAuditPlan> internalAuditPlanRepository)
        {
            _internalAuditPlanRepository = internalAuditPlanRepository;
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId, int ModuleId)
        {
            var planSchid = (from a in _internalAuditPlanRepository.GetAll()
                             where a.Id == MasterRecordId
                             select a.InternalAuditScheduleId).FirstOrDefault();
            CreateOrEditInternalAuditScheduleDto auditS = new CreateOrEditInternalAuditScheduleDto
            {
                Id = planSchid,
                Status = 3
            };
            var id = await _internalAuditSchedulesAppService.CreateOrEdit(auditS);
            ViewBag.MasterRecordId = MasterRecordId;
            ViewBag.ModuleId = ModuleId;

            return View();
        }
    }
}
