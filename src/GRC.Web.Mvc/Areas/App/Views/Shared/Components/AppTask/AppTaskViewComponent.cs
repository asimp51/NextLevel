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
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IAgendaTasksAppService _agendaTasksAppService;


        public AppTaskViewComponent(IAgendaTasksAppService agendaTasksAppService,IRepository<User, long> lookup_userRepository,ITodolistsAppService todolistsAppService,IRepository<AgendaTask> agendaTaskRepository)
        {
            _agendaTaskRepository = agendaTaskRepository;
            _todolistsAppService = todolistsAppService;
            _lookup_userRepository = lookup_userRepository;
            _agendaTasksAppService = agendaTasksAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId, int ModuleId)
        {
            var AgendaTask = (from o in await _agendaTaskRepository.GetAllListAsync()
                              join o1 in await _lookup_userRepository.GetAllListAsync() on o.AssignedTo equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()
                              where o.MasterRecordId == MasterRecordId && o.ModuleId == ModuleId

                              select new GetAgendaTaskForViewDto()
                              {
                                  AgendaTask = new AgendaTaskDto
                                  {
                                      TaskStatus = o.TaskStatus,
                                      TaskPriority = o.TaskPriority,
                                      TaskDetail = o.TaskDetail,
                                      TaskTitle = o.TaskTitle,
                                      ModuleId = o.ModuleId,
                                      Progress = o.Progress,
                                      MasterRecordId = o.MasterRecordId,
                                      Score = o.Score,
                                      ResultType = o.ResultType,
                                      ResultTypeName = o.ResultTypeName,
                                      StartValue = o.StartValue,
                                      TargetValue = o.TargetValue,
                                      Id = o.Id,

                                                                      AssignedTo = o.AssignedTo

                                  },
                                  UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                              });

            var viewModel = new CreateOrEditAgendaTaskModalViewModel()
            {
                AgendaTask = new CreateOrEditAgendaTaskDto(),
                AgendaTaskUserList = await _agendaTasksAppService.GetAllUserForTableDropdown(),
                AgendaTasks = AgendaTask.ToList(),

            };
           

            return View(viewModel);
        }
    }
}
