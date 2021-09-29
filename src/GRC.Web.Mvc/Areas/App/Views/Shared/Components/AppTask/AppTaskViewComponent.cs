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
using GRC.Web.Areas.App.Models.AgendaTasks;

namespace GRC.Web.Areas.App.Views.Shared.Components.AppTask
{
    public class AppTaskViewComponent : GRCViewComponent
    {
        private readonly IRepository<AgendaTask> _agendaTaskRepository;
        private readonly ITodolistsAppService _todolistsAppService;


        public AppTaskViewComponent(ITodolistsAppService todolistsAppService,IRepository<AgendaTask> agendaTaskRepository)
        {
            _agendaTaskRepository = agendaTaskRepository;
            _todolistsAppService = todolistsAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId, int ModuleId)
        {
            var AgendaTask = ObjectMapper.Map<List<CreateOrEditAgendaTaskDto>>(from o in await _agendaTaskRepository.GetAllListAsync()
                                                                               where o.MasterRecordId == MasterRecordId && o.ModuleId == ModuleId
                                                                               select o).ToList();
            var TodoList = new CreateOrEditTodolistViewModel()
            {
                Todolist = new CreateOrEditTodolistDto(),
                TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),
            };
            var viewModel = new CreateOrEditAgendaTaskModalViewModel()
            {
                AgendaTasks  = AgendaTask,
                Todo = TodoList
            };

            return View(viewModel);
        }
    }
}
