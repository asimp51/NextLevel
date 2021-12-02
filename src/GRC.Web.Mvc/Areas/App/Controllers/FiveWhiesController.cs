using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.FiveWhies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_FiveWhies)]
    public class FiveWhiesController : GRCControllerBase
    {
        private readonly IFiveWhiesAppService _fiveWhiesAppService;

        public FiveWhiesController(IFiveWhiesAppService fiveWhiesAppService)
        {
            _fiveWhiesAppService = fiveWhiesAppService;
        }

        public ActionResult Index()
        {
            var model = new FiveWhiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_FiveWhies_Create, AppPermissions.Pages_FiveWhies_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetFiveWhyForEditOutput getFiveWhyForEditOutput;

				if (id.HasValue){
					getFiveWhyForEditOutput = await _fiveWhiesAppService.GetFiveWhyForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getFiveWhyForEditOutput = new GetFiveWhyForEditOutput{
						FiveWhy = new CreateOrEditFiveWhyDto()
					};
				}

				var viewModel = new CreateOrEditFiveWhyModalViewModel()
				{
					FiveWhy = getFiveWhyForEditOutput.FiveWhy,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewFiveWhyModal(int id)
        {
			var getFiveWhyForViewDto = await _fiveWhiesAppService.GetFiveWhyForView(id);

            var model = new FiveWhyViewModel()
            {
                FiveWhy = getFiveWhyForViewDto.FiveWhy
            };

            return PartialView("_ViewFiveWhyModal", model);
        }


    }
}