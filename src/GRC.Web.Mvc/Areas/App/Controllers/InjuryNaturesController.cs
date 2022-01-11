using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InjuryNatures;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InjuryNatures)]
    public class InjuryNaturesController : GRCControllerBase
    {
        private readonly IInjuryNaturesAppService _injuryNaturesAppService;

        public InjuryNaturesController(IInjuryNaturesAppService injuryNaturesAppService)
        {
            _injuryNaturesAppService = injuryNaturesAppService;
        }

        public ActionResult Index()
        {
            var model = new InjuryNaturesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_InjuryNatures_Create, AppPermissions.Pages_InjuryNatures_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetInjuryNatureForEditOutput getInjuryNatureForEditOutput;

				if (id.HasValue){
					getInjuryNatureForEditOutput = await _injuryNaturesAppService.GetInjuryNatureForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInjuryNatureForEditOutput = new GetInjuryNatureForEditOutput{
						InjuryNature = new CreateOrEditInjuryNatureDto()
					};
				}

				var viewModel = new CreateOrEditInjuryNatureModalViewModel()
				{
					InjuryNature = getInjuryNatureForEditOutput.InjuryNature,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewInjuryNatureModal(int id)
        {
			var getInjuryNatureForViewDto = await _injuryNaturesAppService.GetInjuryNatureForView(id);

            var model = new InjuryNatureViewModel()
            {
                InjuryNature = getInjuryNatureForViewDto.InjuryNature
            };

            return PartialView("_ViewInjuryNatureModal", model);
        }


    }
}