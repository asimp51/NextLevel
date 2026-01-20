using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.MRM.Dtos;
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
using GRC.Web.Areas.App.Models.Todolists;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using GRC.Web.Areas.App.Models.KeyResults;
using GRC.Auditing;

namespace GRC.Web.Areas.App.Views.Shared.Components.ObjectiveHistory
{
    public class ObjectiveHistoryViewComponent : GRCViewComponent
    {
                private readonly IAuditLogAppService _auditLogAppService;



        public ObjectiveHistoryViewComponent(IAuditLogAppService auditLogAppService)
        {
            _auditLogAppService = auditLogAppService;
        }
        //public async Task<IViewComponentResult> InvokeAsync(string EntityId)
        //{
        //    var viewModel = await _auditLogAppService.GetAllEntityTypeChanges(EntityId, "GRC.ObjectiveManagement.KeyResult");



        //    return View(viewModel);
        //}
    }
}
