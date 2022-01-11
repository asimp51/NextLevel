using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.EventSubCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_EventSubCategories)]
    public class EventSubCategoriesController : GRCControllerBase
    {
        private readonly IEventSubCategoriesAppService _eventSubCategoriesAppService;

        public EventSubCategoriesController(IEventSubCategoriesAppService eventSubCategoriesAppService)
        {
            _eventSubCategoriesAppService = eventSubCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new EventSubCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_EventSubCategories_Create, AppPermissions.Pages_EventSubCategories_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetEventSubCategoryForEditOutput getEventSubCategoryForEditOutput;

				if (id.HasValue){
					getEventSubCategoryForEditOutput = await _eventSubCategoriesAppService.GetEventSubCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getEventSubCategoryForEditOutput = new GetEventSubCategoryForEditOutput{
						EventSubCategory = new CreateOrEditEventSubCategoryDto()
					};
				}

				var viewModel = new CreateOrEditEventSubCategoryModalViewModel()
				{
					EventSubCategory = getEventSubCategoryForEditOutput.EventSubCategory,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewEventSubCategoryModal(int id)
        {
			var getEventSubCategoryForViewDto = await _eventSubCategoriesAppService.GetEventSubCategoryForView(id);

            var model = new EventSubCategoryViewModel()
            {
                EventSubCategory = getEventSubCategoryForViewDto.EventSubCategory
            };

            return PartialView("_ViewEventSubCategoryModal", model);
        }


    }
}