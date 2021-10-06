using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TaskPriorities;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TaskPriorities)]
    public class TaskPrioritiesController : GRCControllerBase
    {
        private readonly ITaskPrioritiesAppService _taskPrioritiesAppService;

        public TaskPrioritiesController(ITaskPrioritiesAppService taskPrioritiesAppService)
        {
            _taskPrioritiesAppService = taskPrioritiesAppService;
        }

        public ActionResult Index()
        {
            var model = new TaskPrioritiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TaskPriorities_Create, AppPermissions.Pages_TaskPriorities_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTaskPriorityForEditOutput getTaskPriorityForEditOutput;

				if (id.HasValue){
					getTaskPriorityForEditOutput = await _taskPrioritiesAppService.GetTaskPriorityForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTaskPriorityForEditOutput = new GetTaskPriorityForEditOutput{
						TaskPriority = new CreateOrEditTaskPriorityDto()
					};
				}

				var viewModel = new CreateOrEditTaskPriorityModalViewModel()
				{
					TaskPriority = getTaskPriorityForEditOutput.TaskPriority,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTaskPriorityModal(int id)
        {
			var getTaskPriorityForViewDto = await _taskPrioritiesAppService.GetTaskPriorityForView(id);

            var model = new TaskPriorityViewModel()
            {
                TaskPriority = getTaskPriorityForViewDto.TaskPriority
            };

            return PartialView("_ViewTaskPriorityModal", model);
        }


    }
}