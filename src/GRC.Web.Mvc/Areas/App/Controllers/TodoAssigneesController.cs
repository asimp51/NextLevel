using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TodoAssignees;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TodoAssignees)]
    public class TodoAssigneesController : GRCControllerBase
    {
        private readonly ITodoAssigneesAppService _todoAssigneesAppService;

        public TodoAssigneesController(ITodoAssigneesAppService todoAssigneesAppService)
        {
            _todoAssigneesAppService = todoAssigneesAppService;
        }

        public ActionResult Index()
        {
            var model = new TodoAssigneesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TodoAssignees_Create, AppPermissions.Pages_TodoAssignees_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTodoAssigneeForEditOutput getTodoAssigneeForEditOutput;

				if (id.HasValue){
					getTodoAssigneeForEditOutput = await _todoAssigneesAppService.GetTodoAssigneeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTodoAssigneeForEditOutput = new GetTodoAssigneeForEditOutput{
						TodoAssignee = new CreateOrEditTodoAssigneeDto()
					};
				}

				var viewModel = new CreateOrEditTodoAssigneeModalViewModel()
				{
					TodoAssignee = getTodoAssigneeForEditOutput.TodoAssignee,
					TodolistTitle = getTodoAssigneeForEditOutput.TodolistTitle,
					UserName = getTodoAssigneeForEditOutput.UserName,
					TodoAssigneeTodolistList = await _todoAssigneesAppService.GetAllTodolistForTableDropdown(),
					TodoAssigneeUserList = await _todoAssigneesAppService.GetAllUserForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTodoAssigneeModal(int id)
        {
			var getTodoAssigneeForViewDto = await _todoAssigneesAppService.GetTodoAssigneeForView(id);

            var model = new TodoAssigneeViewModel()
            {
                TodoAssignee = getTodoAssigneeForViewDto.TodoAssignee
                , TodolistTitle = getTodoAssigneeForViewDto.TodolistTitle 

                , UserName = getTodoAssigneeForViewDto.UserName 

            };

            return PartialView("_ViewTodoAssigneeModal", model);
        }


    }
}