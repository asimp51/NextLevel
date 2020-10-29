using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ManagementReviews;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementReviews)]
    public class ManagementReviewsController : GRCControllerBase
    {
        private readonly IManagementReviewsAppService _managementReviewsAppService;

        public ManagementReviewsController(IManagementReviewsAppService managementReviewsAppService)
        {
            _managementReviewsAppService = managementReviewsAppService;
        }

        public ActionResult Index()
        {
            var model = new ManagementReviewsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ManagementReviews_Create, AppPermissions.Pages_ManagementReviews_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetManagementReviewForEditOutput getManagementReviewForEditOutput;

				if (id.HasValue){
					getManagementReviewForEditOutput = await _managementReviewsAppService.GetManagementReviewForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getManagementReviewForEditOutput = new GetManagementReviewForEditOutput{
						ManagementReview = new CreateOrEditManagementReviewDto()
					};
				getManagementReviewForEditOutput.ManagementReview.MeetingDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditManagementReviewViewModel()
				{
					ManagementReview = getManagementReviewForEditOutput.ManagementReview,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewManagementReview(int id)
        {
			var getManagementReviewForViewDto = await _managementReviewsAppService.GetManagementReviewForView(id);

            var model = new ManagementReviewViewModel()
            {
                ManagementReview = getManagementReviewForViewDto.ManagementReview
            };

            return View(model);
        }


    }
}