using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TodoPriorities;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_TodoPriorities)]
    public class TodoPrioritiesController : GRCControllerBase
    {
        private readonly ITodoPrioritiesAppService _todoPrioritiesAppService;

        public TodoPrioritiesController(ITodoPrioritiesAppService todoPrioritiesAppService)
        {
            _todoPrioritiesAppService = todoPrioritiesAppService;
        }

        public ActionResult Index()
        {
            var model = new TodoPrioritiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_Administration_TodoPriorities_Create, AppPermissions.Pages_Administration_TodoPriorities_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTodoPriorityForEditOutput getTodoPriorityForEditOutput;

				if (id.HasValue){
					getTodoPriorityForEditOutput = await _todoPrioritiesAppService.GetTodoPriorityForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTodoPriorityForEditOutput = new GetTodoPriorityForEditOutput{
						TodoPriority = new CreateOrEditTodoPriorityDto()
					};
				}

				var viewModel = new CreateOrEditTodoPriorityModalViewModel()
				{
					TodoPriority = getTodoPriorityForEditOutput.TodoPriority,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTodoPriorityModal(int id)
        {
			var getTodoPriorityForViewDto = await _todoPrioritiesAppService.GetTodoPriorityForView(id);

            var model = new TodoPriorityViewModel()
            {
                TodoPriority = getTodoPriorityForViewDto.TodoPriority
            };

            return PartialView("_ViewTodoPriorityModal", model);
        }


    }
}