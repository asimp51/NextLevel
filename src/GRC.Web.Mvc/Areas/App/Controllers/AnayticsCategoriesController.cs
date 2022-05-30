using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AnayticsCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Analytics;
using GRC.Analytics.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AnayticsCategories)]
    public class AnayticsCategoriesController : GRCControllerBase
    {
        private readonly IAnayticsCategoriesAppService _anayticsCategoriesAppService;

        public AnayticsCategoriesController(IAnayticsCategoriesAppService anayticsCategoriesAppService)
        {
            _anayticsCategoriesAppService = anayticsCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new AnayticsCategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_AnayticsCategories_Create, AppPermissions.Pages_AnayticsCategories_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetAnayticsCategoryForEditOutput getAnayticsCategoryForEditOutput;

				if (id.HasValue){
					getAnayticsCategoryForEditOutput = await _anayticsCategoriesAppService.GetAnayticsCategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAnayticsCategoryForEditOutput = new GetAnayticsCategoryForEditOutput{
						AnayticsCategory = new CreateOrEditAnayticsCategoryDto()
					};
				}

				var viewModel = new CreateOrEditAnayticsCategoryViewModel()
				{
					AnayticsCategory = getAnayticsCategoryForEditOutput.AnayticsCategory,                
				};

				return View(viewModel);
			}

		[AbpMvcAuthorize(AppPermissions.Pages_AnayticsCategories_Create, AppPermissions.Pages_AnayticsCategories_Edit)]

		public async Task<PartialViewResult> CreateOrEditModal(int? id, long? parentId)
		{
			GetAnayticsCategoryForEditOutput getAnayticsCategoryForEditOutput;

			if (id.HasValue)
			{
				getAnayticsCategoryForEditOutput = await _anayticsCategoriesAppService.GetAnayticsCategoryForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getAnayticsCategoryForEditOutput = new GetAnayticsCategoryForEditOutput
				{
					AnayticsCategory = new CreateOrEditAnayticsCategoryDto
					{
						ParentId = parentId
					}
				};
			}

			var viewModel = new CreateOrEditAnayticsCategoryViewModel()
			{
				AnayticsCategory = getAnayticsCategoryForEditOutput.AnayticsCategory,
			};

			return PartialView("_CreateOrEditModal", viewModel);
		}

		public async Task<ActionResult> ViewAnayticsCategory(int id)
        {
			var getAnayticsCategoryForViewDto = await _anayticsCategoriesAppService.GetAnayticsCategoryForView(id);

            var model = new AnayticsCategoryViewModel()
            {
                AnayticsCategory = getAnayticsCategoryForViewDto.AnayticsCategory
            };

            return View(model);
        }


    }
}