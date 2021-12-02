using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.HSESubs;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE;
using GRC.HSE.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_HSESubs)]
    public class HSESubsController : GRCControllerBase
    {
        private readonly IHSESubsAppService _hseSubsAppService;

        public HSESubsController(IHSESubsAppService hseSubsAppService)
        {
            _hseSubsAppService = hseSubsAppService;
        }

        public ActionResult Index()
        {
            var model = new HSESubsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_HSESubs_Create, AppPermissions.Pages_HSESubs_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetHSESubForEditOutput getHSESubForEditOutput;

				if (id.HasValue){
					getHSESubForEditOutput = await _hseSubsAppService.GetHSESubForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getHSESubForEditOutput = new GetHSESubForEditOutput{
						HSESub = new CreateOrEditHSESubDto()
					};
				}

				var viewModel = new CreateOrEditHSESubViewModel()
				{
					HSESub = getHSESubForEditOutput.HSESub,
					HSECategoryName = getHSESubForEditOutput.HSECategoryName,
					HSESubHSECategoryList = await _hseSubsAppService.GetAllHSECategoryForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewHSESub(int id)
        {
			var getHSESubForViewDto = await _hseSubsAppService.GetHSESubForView(id);

            var model = new HSESubViewModel()
            {
                HSESub = getHSESubForViewDto.HSESub
                , HSECategoryName = getHSESubForViewDto.HSECategoryName 

            };

            return View(model);
        }


    }
}