using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AnalyticsTwelves;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Analytics;
using GRC.Analytics.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelves)]
    public class AnalyticsTwelvesController : GRCControllerBase
    {
        private readonly IAnalyticsTwelvesAppService _analyticsTwelvesAppService;

        public AnalyticsTwelvesController(IAnalyticsTwelvesAppService analyticsTwelvesAppService)
        {
            _analyticsTwelvesAppService = analyticsTwelvesAppService;
        }

        public ActionResult Index()
        {
            var model = new AnalyticsTwelvesViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

        public ActionResult Setup()
        {

            var model = new AnalyticsTwelvesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelves_Create, AppPermissions.Pages_AnalyticsTwelves_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetAnalyticsTwelveForEditOutput getAnalyticsTwelveForEditOutput;

				if (id.HasValue){
					getAnalyticsTwelveForEditOutput = await _analyticsTwelvesAppService.GetAnalyticsTwelveForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAnalyticsTwelveForEditOutput = new GetAnalyticsTwelveForEditOutput{
						AnalyticsTwelve = new CreateOrEditAnalyticsTwelveDto()
					};
				getAnalyticsTwelveForEditOutput.AnalyticsTwelve.StartDate = DateTime.Now;
				getAnalyticsTwelveForEditOutput.AnalyticsTwelve.EndDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditAnalyticsTwelveViewModel()
				{
					AnalyticsTwelve = getAnalyticsTwelveForEditOutput.AnalyticsTwelve,
					UserName = getAnalyticsTwelveForEditOutput.UserName,
					OrganizationUnitDisplayName = getAnalyticsTwelveForEditOutput.OrganizationUnitDisplayName,
					HSESiteSiteName = getAnalyticsTwelveForEditOutput.HSESiteSiteName,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewAnalyticsTwelve(int id)
        {
			var getAnalyticsTwelveForViewDto = await _analyticsTwelvesAppService.GetAnalyticsTwelveForView(id);

            var model = new AnalyticsTwelveViewModel()
            {
                AnalyticsTwelve = getAnalyticsTwelveForViewDto.AnalyticsTwelve
                , UserName = getAnalyticsTwelveForViewDto.UserName 

                , OrganizationUnitDisplayName = getAnalyticsTwelveForViewDto.OrganizationUnitDisplayName 

                , HSESiteSiteName = getAnalyticsTwelveForViewDto.HSESiteSiteName 

            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelves_Create, AppPermissions.Pages_AnalyticsTwelves_Edit)]
        public PartialViewResult UserLookupTableModal(long? id, string displayName)
        {
            var viewModel = new AnalyticsTwelveUserLookupTableViewModel()
            {
                Id = id,
                DisplayName = displayName,
                FilterText = ""
            };

            return PartialView("_AnalyticsTwelveUserLookupTableModal", viewModel);
        }
        [AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelves_Create, AppPermissions.Pages_AnalyticsTwelves_Edit)]
        public PartialViewResult OrganizationUnitLookupTableModal(long? id, string displayName)
        {
            var viewModel = new AnalyticsTwelveOrganizationUnitLookupTableViewModel()
            {
                Id = id,
                DisplayName = displayName,
                FilterText = ""
            };

            return PartialView("_AnalyticsTwelveOrganizationUnitLookupTableModal", viewModel);
        }
        [AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelves_Create, AppPermissions.Pages_AnalyticsTwelves_Edit)]
        public PartialViewResult HSESiteLookupTableModal(int? id, string displayName)
        {
            var viewModel = new AnalyticsTwelveHSESiteLookupTableViewModel()
            {
                Id = id,
                DisplayName = displayName,
                FilterText = ""
            };

            return PartialView("_AnalyticsTwelveHSESiteLookupTableModal", viewModel);
        }

    }
}