using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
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
using System.Collections.Generic;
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
        public async Task<IViewComponentResult> InvokeAsync(int TaskId, int ModuleId,List<RiskHazardDto> Hazard,bool IsRisk)
        {
            if(IsRisk)
            {
                int? tCount = 0;
                foreach(var itm in Hazard)
                { 
                     tCount+= await _todolistsAppService.TodoCountbyHazard(itm.Id);
                }
                ViewBag.IsRisk = IsRisk;
                ViewBag.Count = tCount;
                var todo = new List<GetTodolistForViewDto>();
                return View(todo);

            }
            {
                var todolist = await _todolistsAppService.GetAllTodo(TaskId, ModuleId);
                ViewBag.TaskId = TaskId;
                return View(todolist);
            }
        }
    }
}
