using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TaskStatuses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TaskStatuses)]
    public class TaskStatusesController : GRCControllerBase
    {
        private readonly ITaskStatusesAppService _taskStatusesAppService;

        public TaskStatusesController(ITaskStatusesAppService taskStatusesAppService)
        {
            _taskStatusesAppService = taskStatusesAppService;
        }

        public ActionResult Index()
        {
            var model = new TaskStatusesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TaskStatuses_Create, AppPermissions.Pages_TaskStatuses_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id,int? projectId)
			{
				GetTaskStatusForEditOutput getTaskStatusForEditOutput;

				if (id.HasValue){
					getTaskStatusForEditOutput = await _taskStatusesAppService.GetTaskStatusForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTaskStatusForEditOutput = new GetTaskStatusForEditOutput{
						TaskStatus = new CreateOrEditTaskStatusDto
                        {
                            ProjectId= projectId
                        }
					};
				}

				var viewModel = new CreateOrEditTaskStatusModalViewModel()
				{
					TaskStatus = getTaskStatusForEditOutput.TaskStatus,  
                    
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTaskStatusModal(int id)
        {
			var getTaskStatusForViewDto = await _taskStatusesAppService.GetTaskStatusForView(id);

            var model = new TaskStatusViewModel()
            {
                TaskStatus = getTaskStatusForViewDto.TaskStatus
            };

            return PartialView("_ViewTaskStatusModal", model);
        }


    }
}