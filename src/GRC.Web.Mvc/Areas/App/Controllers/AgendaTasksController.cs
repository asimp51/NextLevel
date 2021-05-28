using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AgendaTasks;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using GRC.Web.Areas.App.Models.Todolists;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AgendaTasks)]
    public class AgendaTasksController : GRCControllerBase
    {
        private readonly IAgendaTasksAppService _agendaTasksAppService;
        private readonly IRepository<Todolist> _todolistRepository;


        public AgendaTasksController(IRepository<Todolist> todolistRepository,IAgendaTasksAppService agendaTasksAppService)
        {
            _agendaTasksAppService = agendaTasksAppService;
            _todolistRepository = todolistRepository;
        }

        public ActionResult Index()
        {
            var model = new AgendaTasksViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_AgendaTasks_Create, AppPermissions.Pages_AgendaTasks_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetAgendaTaskForEditOutput getAgendaTaskForEditOutput;
            List<TodolistsViewModel> Todolist=new List<TodolistsViewModel>();

                if (id.HasValue){
					getAgendaTaskForEditOutput = await _agendaTasksAppService.GetAgendaTaskForEdit(new EntityDto { Id = (int) id });
               Todolist = ObjectMapper.Map<List<TodolistsViewModel>> (from a in await _todolistRepository.GetAllListAsync()
                                where a.TaskId == id
                                select a).ToList();

            }
            else {
					getAgendaTaskForEditOutput = new GetAgendaTaskForEditOutput{
						AgendaTask = new CreateOrEditAgendaTaskDto()
					};
				getAgendaTaskForEditOutput.AgendaTask.TargetDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditAgendaTaskModalViewModel()
				{
					AgendaTask = getAgendaTaskForEditOutput.AgendaTask,       
                    Todolist= Todolist
                };

				return PartialView("_CreateOrEditModal", viewModel);
			}


        [HttpPost]
        public async Task<PartialViewResult> GetTodo(int? id)
        {
            var Todolist = ObjectMapper.Map <List<TodolistsViewModel>>(from a in await _todolistRepository.GetAllListAsync()
                                                                       where a.TaskId == id
                                                                       select a).ToList();

            return PartialView("_subTaskList", Todolist);
        }

        public async Task<PartialViewResult> ViewAgendaTaskModal(int id)
        {
			var getAgendaTaskForViewDto = await _agendaTasksAppService.GetAgendaTaskForView(id);

            var model = new AgendaTaskViewModel()
            {
                AgendaTask = getAgendaTaskForViewDto.AgendaTask
            };

            return PartialView("_ViewAgendaTaskModal", model);
        }


    }
}