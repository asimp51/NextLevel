using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AnalyticReportDetails;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Analytics;
using GRC.Analytics.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AnalyticReportDetails)]
    public class AnalyticReportDetailsController : GRCControllerBase
    {
        private readonly IAnalyticReportDetailsAppService _analyticReportDetailsAppService;

        public AnalyticReportDetailsController(IAnalyticReportDetailsAppService analyticReportDetailsAppService)
        {
            _analyticReportDetailsAppService = analyticReportDetailsAppService;
        }

        public ActionResult Index()
        {
            var model = new AnalyticReportDetailsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_AnalyticReportDetails_Create, AppPermissions.Pages_AnalyticReportDetails_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetAnalyticReportDetailForEditOutput getAnalyticReportDetailForEditOutput;

				if (id.HasValue){
					getAnalyticReportDetailForEditOutput = await _analyticReportDetailsAppService.GetAnalyticReportDetailForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAnalyticReportDetailForEditOutput = new GetAnalyticReportDetailForEditOutput{
						AnalyticReportDetail = new CreateOrEditAnalyticReportDetailDto()
					};
				}

				var viewModel = new CreateOrEditAnalyticReportDetailModalViewModel()
				{
					AnalyticReportDetail = getAnalyticReportDetailForEditOutput.AnalyticReportDetail,
					AnalyticReportReportName = getAnalyticReportDetailForEditOutput.AnalyticReportReportName,
					AnayticsCategoryDisplayName = getAnalyticReportDetailForEditOutput.AnayticsCategoryDisplayName,
					AnalyticReportDetailAnalyticReportList = await _analyticReportDetailsAppService.GetAllAnalyticReportForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewAnalyticReportDetailModal(int id)
        {
			var getAnalyticReportDetailForViewDto = await _analyticReportDetailsAppService.GetAnalyticReportDetailForView(id);

            var model = new AnalyticReportDetailViewModel()
            {
                AnalyticReportDetail = getAnalyticReportDetailForViewDto.AnalyticReportDetail
                , AnalyticReportReportName = getAnalyticReportDetailForViewDto.AnalyticReportReportName 

                , AnayticsCategoryDisplayName = getAnalyticReportDetailForViewDto.AnayticsCategoryDisplayName 

            };

            return PartialView("_ViewAnalyticReportDetailModal", model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_AnalyticReportDetails_Create, AppPermissions.Pages_AnalyticReportDetails_Edit)]
        public PartialViewResult AnayticsCategoryLookupTableModal(int? id, string displayName)
        {
            var viewModel = new AnalyticReportDetailAnayticsCategoryLookupTableViewModel()
            {
                Id = id,
                DisplayName = displayName,
                FilterText = ""
            };

            return PartialView("_AnalyticReportDetailAnayticsCategoryLookupTableModal", viewModel);
        }

    }
}