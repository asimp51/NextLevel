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
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AgendaTasks)]
    public class AgendaTasksController : GRCControllerBase
    {
        private readonly IAgendaTasksAppService _agendaTasksAppService;

        public AgendaTasksController(IAgendaTasksAppService agendaTasksAppService)
        {
            _agendaTasksAppService = agendaTasksAppService;
        }

        public ActionResult Index()
        {
            var model = new AgendaTasksViewModel
			{
				//FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_AgendaTasks_Create, AppPermissions.Pages_AgendaTasks_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetAgendaTaskForEditOutput getAgendaTaskForEditOutput;

				if (id.HasValue){
					getAgendaTaskForEditOutput = await _agendaTasksAppService.GetAgendaTaskForEdit(new EntityDto { Id = (int) id });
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
					UserName = getAgendaTaskForEditOutput.UserName,
					AgendaTaskUserList = await _agendaTasksAppService.GetAllUserForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}


       

        [HttpPost]
        public async Task<PartialViewResult> AddTasks(List<CreateOrEditAgendaTaskDto> summaryItems)
        {
            List<CreateOrEditAgendaTaskDto> TaskItem = new List<CreateOrEditAgendaTaskDto>();

            if (summaryItems != null)
            {


                foreach (var items in summaryItems)
                {
                    var Task = new CreateOrEditAgendaTaskDto();
                    Task.TaskTitle = items.TaskTitle;
                    Task.TaskDetail = items.TaskDetail;
                    Task.TargetDate = items.TargetDate;
                    Task.TaskStatus = items.TaskStatus;
                    Task.AssignedTo = items.AssignedTo;
                    Task.TaskPriority = items.TaskPriority;
                    Task.FilePath = items.FilePath;
                    Task.Progress = items.Progress;
                    TaskItem.Add(Task);
                }



            }
            return PartialView("_AgendaTask", TaskItem);
        }


        public async Task<PartialViewResult> ViewAgendaTaskModal(int id)
        {
			var getAgendaTaskForViewDto = await _agendaTasksAppService.GetAgendaTaskForView(id);

            var model = new AgendaTaskViewModel()
            {
                AgendaTask = getAgendaTaskForViewDto.AgendaTask
                , UserName = getAgendaTaskForViewDto.UserName 

            };

            return PartialView("_ViewAgendaTaskModal", model);
        }


    }
}