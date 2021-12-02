using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.HSECategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE;
using GRC.HSE.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_HSECategories)]
    public class HSECategoriesController : GRCControllerBase
    {
        private readonly IHSECategoriesAppService _hseCategoriesAppService;

        public HSECategoriesController(IHSECategoriesAppService hseCategoriesAppService)
        {
            _hseCategoriesAppService = hseCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new HSECategoriesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_HSECategories_Create, AppPermissions.Pages_HSECategories_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetHSECategoryForEditOutput getHSECategoryForEditOutput;

				if (id.HasValue){
					getHSECategoryForEditOutput = await _hseCategoriesAppService.GetHSECategoryForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getHSECategoryForEditOutput = new GetHSECategoryForEditOutput{
						HSECategory = new CreateOrEditHSECategoryDto()
					};
				}

				var viewModel = new CreateOrEditHSECategoryModalViewModel()
				{
					HSECategory = getHSECategoryForEditOutput.HSECategory,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewHSECategoryModal(int id)
        {
			var getHSECategoryForViewDto = await _hseCategoriesAppService.GetHSECategoryForView(id);

            var model = new HSECategoryViewModel()
            {
                HSECategory = getHSECategoryForViewDto.HSECategory
            };

            return PartialView("_ViewHSECategoryModal", model);
        }


    }
}