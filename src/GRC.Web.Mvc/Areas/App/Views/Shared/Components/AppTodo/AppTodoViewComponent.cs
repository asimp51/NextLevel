using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using Chilkat;
using DevExpress.Office.Utils;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.AppTodo
{
    public class AppTodoViewComponent : GRCViewComponent
    {
        private readonly ITodolistsAppService _todolistsAppService;


        public AppTodoViewComponent(ITodolistsAppService todolistsAppService)
        {
            _todolistsAppService = todolistsAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int TaskId, int ModuleId,int Hazard,bool IsRisk,bool IsDashboard)
        {
            ViewBag.IsRisk = IsRisk;
            ViewBag.Count = 0;
            ViewBag.Id = 0;
            ViewBag.TaskId = 0;
            ViewBag.IsDashboard = IsDashboard;

            if (IsRisk)
            {
                ViewBag.Id = Hazard;
                var task = await _todolistsAppService.TodoCountbyHazard(Hazard);
             
                ViewBag.Count = task.Count();
                return View(task);

            }
            if (IsDashboard)
            {
                ViewBag.Id = Hazard;
                IEnumerable<dynamic> taskC = await _todolistsAppService.RiskTaskCount(Hazard);
                   ViewBag.Count = taskC.Count();
                List<GetTodolistForViewDto> task = new List<GetTodolistForViewDto>();
                return View(task);

            }
            {
                var todolist = await _todolistsAppService.GetAllTodo(TaskId, ModuleId);
                ViewBag.TaskId = TaskId;
                return View(todolist);
            }
        }
    }
}
