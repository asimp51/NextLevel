using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.EnvironmentConditions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_EnvironmentConditions)]
    public class EnvironmentConditionsController : GRCControllerBase
    {
        private readonly IEnvironmentConditionsAppService _environmentConditionsAppService;

        public EnvironmentConditionsController(IEnvironmentConditionsAppService environmentConditionsAppService)
        {
            _environmentConditionsAppService = environmentConditionsAppService;
        }

        public ActionResult Index()
        {
            var model = new EnvironmentConditionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_EnvironmentConditions_Create, AppPermissions.Pages_EnvironmentConditions_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetEnvironmentConditionForEditOutput getEnvironmentConditionForEditOutput;

				if (id.HasValue){
					getEnvironmentConditionForEditOutput = await _environmentConditionsAppService.GetEnvironmentConditionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getEnvironmentConditionForEditOutput = new GetEnvironmentConditionForEditOutput{
						EnvironmentCondition = new CreateOrEditEnvironmentConditionDto()
					};
				}

				var viewModel = new CreateOrEditEnvironmentConditionModalViewModel()
				{
					EnvironmentCondition = getEnvironmentConditionForEditOutput.EnvironmentCondition,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewEnvironmentConditionModal(int id)
        {
			var getEnvironmentConditionForViewDto = await _environmentConditionsAppService.GetEnvironmentConditionForView(id);

            var model = new EnvironmentConditionViewModel()
            {
                EnvironmentCondition = getEnvironmentConditionForViewDto.EnvironmentCondition
            };

            return PartialView("_ViewEnvironmentConditionModal", model);
        }


    }
}