using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InjuryClassifications;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InjuryClassifications)]
    public class InjuryClassificationsController : GRCControllerBase
    {
        private readonly IInjuryClassificationsAppService _injuryClassificationsAppService;

        public InjuryClassificationsController(IInjuryClassificationsAppService injuryClassificationsAppService)
        {
            _injuryClassificationsAppService = injuryClassificationsAppService;
        }

        public ActionResult Index()
        {
            var model = new InjuryClassificationsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_InjuryClassifications_Create, AppPermissions.Pages_InjuryClassifications_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetInjuryClassificationForEditOutput getInjuryClassificationForEditOutput;

				if (id.HasValue){
					getInjuryClassificationForEditOutput = await _injuryClassificationsAppService.GetInjuryClassificationForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInjuryClassificationForEditOutput = new GetInjuryClassificationForEditOutput{
						InjuryClassification = new CreateOrEditInjuryClassificationDto()
					};
				}

				var viewModel = new CreateOrEditInjuryClassificationModalViewModel()
				{
					InjuryClassification = getInjuryClassificationForEditOutput.InjuryClassification,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewInjuryClassificationModal(int id)
        {
			var getInjuryClassificationForViewDto = await _injuryClassificationsAppService.GetInjuryClassificationForView(id);

            var model = new InjuryClassificationViewModel()
            {
                InjuryClassification = getInjuryClassificationForViewDto.InjuryClassification
            };

            return PartialView("_ViewInjuryClassificationModal", model);
        }


    }
}