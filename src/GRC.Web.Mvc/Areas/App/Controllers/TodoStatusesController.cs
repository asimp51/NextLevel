using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TodoStatuses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_TodoStatuses)]
    public class TodoStatusesController : GRCControllerBase
    {
        private readonly ITodoStatusesAppService _todoStatusesAppService;

        public TodoStatusesController(ITodoStatusesAppService todoStatusesAppService)
        {
            _todoStatusesAppService = todoStatusesAppService;
        }

        public ActionResult Index()
        {
            var model = new TodoStatusesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_Administration_TodoStatuses_Create, AppPermissions.Pages_Administration_TodoStatuses_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTodoStatusForEditOutput getTodoStatusForEditOutput;

				if (id.HasValue){
					getTodoStatusForEditOutput = await _todoStatusesAppService.GetTodoStatusForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTodoStatusForEditOutput = new GetTodoStatusForEditOutput{
						TodoStatus = new CreateOrEditTodoStatusDto()
					};
				}

				var viewModel = new CreateOrEditTodoStatusModalViewModel()
				{
					TodoStatus = getTodoStatusForEditOutput.TodoStatus,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTodoStatusModal(int id)
        {
			var getTodoStatusForViewDto = await _todoStatusesAppService.GetTodoStatusForView(id);

            var model = new TodoStatusViewModel()
            {
                TodoStatus = getTodoStatusForViewDto.TodoStatus
            };

            return PartialView("_ViewTodoStatusModal", model);
        }


    }
}