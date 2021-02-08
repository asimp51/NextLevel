using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ExternalIssuePositiveImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ExternalIssuePositiveImpacts)]
    public class ExternalIssuePositiveImpactsController : GRCControllerBase
    {
        private readonly IExternalIssuePositiveImpactsAppService _externalIssuePositiveImpactsAppService;

        public ExternalIssuePositiveImpactsController(IExternalIssuePositiveImpactsAppService externalIssuePositiveImpactsAppService)
        {
            _externalIssuePositiveImpactsAppService = externalIssuePositiveImpactsAppService;
        }

        public ActionResult Index()
        {
            var model = new ExternalIssuePositiveImpactsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ExternalIssuePositiveImpacts_Create, AppPermissions.Pages_ExternalIssuePositiveImpacts_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetExternalIssuePositiveImpactForEditOutput getExternalIssuePositiveImpactForEditOutput;

				if (id.HasValue){
					getExternalIssuePositiveImpactForEditOutput = await _externalIssuePositiveImpactsAppService.GetExternalIssuePositiveImpactForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getExternalIssuePositiveImpactForEditOutput = new GetExternalIssuePositiveImpactForEditOutput{
						ExternalIssuePositiveImpact = new CreateOrEditExternalIssuePositiveImpactDto()
					};
				}

				var viewModel = new CreateOrEditExternalIssuePositiveImpactViewModel()
				{
					ExternalIssuePositiveImpact = getExternalIssuePositiveImpactForEditOutput.ExternalIssuePositiveImpact,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewExternalIssuePositiveImpact(int id)
        {
			var getExternalIssuePositiveImpactForViewDto = await _externalIssuePositiveImpactsAppService.GetExternalIssuePositiveImpactForView(id);

            var model = new ExternalIssuePositiveImpactViewModel()
            {
                ExternalIssuePositiveImpact = getExternalIssuePositiveImpactForViewDto.ExternalIssuePositiveImpact
            };

            return View(model);
        }


    }
}