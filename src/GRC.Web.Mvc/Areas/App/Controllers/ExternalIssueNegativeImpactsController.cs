using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ExternalIssueNegativeImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ExternalIssueNegativeImpacts)]
    public class ExternalIssueNegativeImpactsController : GRCControllerBase
    {
        private readonly IExternalIssueNegativeImpactsAppService _externalIssueNegativeImpactsAppService;

        public ExternalIssueNegativeImpactsController(IExternalIssueNegativeImpactsAppService externalIssueNegativeImpactsAppService)
        {
            _externalIssueNegativeImpactsAppService = externalIssueNegativeImpactsAppService;
        }

        public ActionResult Index()
        {
            var model = new ExternalIssueNegativeImpactsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ExternalIssueNegativeImpacts_Create, AppPermissions.Pages_ExternalIssueNegativeImpacts_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetExternalIssueNegativeImpactForEditOutput getExternalIssueNegativeImpactForEditOutput;

				if (id.HasValue){
					getExternalIssueNegativeImpactForEditOutput = await _externalIssueNegativeImpactsAppService.GetExternalIssueNegativeImpactForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getExternalIssueNegativeImpactForEditOutput = new GetExternalIssueNegativeImpactForEditOutput{
						ExternalIssueNegativeImpact = new CreateOrEditExternalIssueNegativeImpactDto()
					};
				}

				var viewModel = new CreateOrEditExternalIssueNegativeImpactModalViewModel()
				{
					ExternalIssueNegativeImpact = getExternalIssueNegativeImpactForEditOutput.ExternalIssueNegativeImpact,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewExternalIssueNegativeImpactModal(int id)
        {
			var getExternalIssueNegativeImpactForViewDto = await _externalIssueNegativeImpactsAppService.GetExternalIssueNegativeImpactForView(id);

            var model = new ExternalIssueNegativeImpactViewModel()
            {
                ExternalIssueNegativeImpact = getExternalIssueNegativeImpactForViewDto.ExternalIssueNegativeImpact
            };

            return PartialView("_ViewExternalIssueNegativeImpactModal", model);
        }


    }
}