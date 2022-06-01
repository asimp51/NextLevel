using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AnalyticsTwelveDetails;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Analytics;
using GRC.Analytics.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails)]
    public class AnalyticsTwelveDetailsController : GRCControllerBase
    {
        private readonly IAnalyticsTwelveDetailsAppService _analyticsTwelveDetailsAppService;

        public AnalyticsTwelveDetailsController(IAnalyticsTwelveDetailsAppService analyticsTwelveDetailsAppService)
        {
            _analyticsTwelveDetailsAppService = analyticsTwelveDetailsAppService;
        }

        public ActionResult Index()
        {
            var model = new AnalyticsTwelveDetailsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_AnalyticsTwelveDetails_Create, AppPermissions.Pages_AnalyticsTwelveDetails_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetAnalyticsTwelveDetailForEditOutput getAnalyticsTwelveDetailForEditOutput;

				if (id.HasValue){
					getAnalyticsTwelveDetailForEditOutput = await _analyticsTwelveDetailsAppService.GetAnalyticsTwelveDetailForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAnalyticsTwelveDetailForEditOutput = new GetAnalyticsTwelveDetailForEditOutput{
						AnalyticsTwelveDetail = new CreateOrEditAnalyticsTwelveDetailDto()
					};
				}

				var viewModel = new CreateOrEditAnalyticsTwelveDetailViewModel()
				{
					AnalyticsTwelveDetail = getAnalyticsTwelveDetailForEditOutput.AnalyticsTwelveDetail,
					AnalyticsTwelveTitle = getAnalyticsTwelveDetailForEditOutput.AnalyticsTwelveTitle,
					AnayticsCategoryDisplayName = getAnalyticsTwelveDetailForEditOutput.AnayticsCategoryDisplayName,
					AnalyticsTwelveDetailAnalyticsTwelveList = await _analyticsTwelveDetailsAppService.GetAllAnalyticsTwelveForTableDropdown(),
					AnalyticsTwelveDetailAnayticsCategoryList = await _analyticsTwelveDetailsAppService.GetAllAnayticsCategoryForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewAnalyticsTwelveDetail(int id)
        {
			var getAnalyticsTwelveDetailForViewDto = await _analyticsTwelveDetailsAppService.GetAnalyticsTwelveDetailForView(id);

            var model = new AnalyticsTwelveDetailViewModel()
            {
                AnalyticsTwelveDetail = getAnalyticsTwelveDetailForViewDto.AnalyticsTwelveDetail
                , AnalyticsTwelveTitle = getAnalyticsTwelveDetailForViewDto.AnalyticsTwelveTitle 

                , AnayticsCategoryDisplayName = getAnalyticsTwelveDetailForViewDto.AnayticsCategoryDisplayName 

            };

            return View(model);
        }


    }
}