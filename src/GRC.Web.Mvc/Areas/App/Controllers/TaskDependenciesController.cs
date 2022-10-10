using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TaskDependencies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TaskDependencies)]
    public class TaskDependenciesController : GRCControllerBase
    {
        private readonly ITaskDependenciesAppService _taskDependenciesAppService;

        public TaskDependenciesController(ITaskDependenciesAppService taskDependenciesAppService)
        {
            _taskDependenciesAppService = taskDependenciesAppService;
        }

        public ActionResult Index()
        {
            var model = new TaskDependenciesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TaskDependencies_Create, AppPermissions.Pages_TaskDependencies_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTaskDependencyForEditOutput getTaskDependencyForEditOutput;

				if (id.HasValue){
					getTaskDependencyForEditOutput = await _taskDependenciesAppService.GetTaskDependencyForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTaskDependencyForEditOutput = new GetTaskDependencyForEditOutput{
						TaskDependency = new CreateOrEditTaskDependencyDto()
					};
				}

				var viewModel = new CreateOrEditTaskDependencyModalViewModel()
				{
					TaskDependency = getTaskDependencyForEditOutput.TaskDependency,
					TodolistTitle = getTaskDependencyForEditOutput.TodolistTitle,
					TaskDependencyTodolistList = await _taskDependenciesAppService.GetAllTodolistForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTaskDependencyModal(int id)
        {
			var getTaskDependencyForViewDto = await _taskDependenciesAppService.GetTaskDependencyForView(id);

            var model = new TaskDependencyViewModel()
            {
                TaskDependency = getTaskDependencyForViewDto.TaskDependency
                , TodolistTitle = getTaskDependencyForViewDto.TodolistTitle 

            };

            return PartialView("_ViewTaskDependencyModal", model);
        }


    }
}