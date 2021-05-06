using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Todolists)]
    public class TodolistsController : GRCControllerBase
    {
        private readonly ITodolistsAppService _todolistsAppService;

        public TodolistsController(ITodolistsAppService todolistsAppService)
        {
            _todolistsAppService = todolistsAppService;
        }

        public ActionResult Index()
        {
            var model = new TodolistsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Todolists_Create, AppPermissions.Pages_Todolists_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTodolistForEditOutput getTodolistForEditOutput;

				if (id.HasValue){
					getTodolistForEditOutput = await _todolistsAppService.GetTodolistForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTodolistForEditOutput = new GetTodolistForEditOutput{
						Todolist = new CreateOrEditTodolistDto()
					};
				getTodolistForEditOutput.Todolist.DueDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditTodolistViewModel()
				{
					Todolist = getTodolistForEditOutput.Todolist,
					UserName = getTodolistForEditOutput.UserName,
					TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTodolist(int id)
        {
			var getTodolistForViewDto = await _todolistsAppService.GetTodolistForView(id);

            var model = new TodolistViewModel()
            {
                Todolist = getTodolistForViewDto.Todolist
                , UserName = getTodolistForViewDto.UserName 

            };

            return View(model);
        }


    }
}