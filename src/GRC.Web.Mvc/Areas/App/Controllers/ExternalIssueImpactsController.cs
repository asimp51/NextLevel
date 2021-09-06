using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ExternalIssueImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ExternalIssueImpacts)]
    public class ExternalIssueImpactsController : GRCControllerBase
    {
        private readonly IExternalIssueImpactsAppService _externalIssueImpactsAppService;

        public ExternalIssueImpactsController(IExternalIssueImpactsAppService externalIssueImpactsAppService)
        {
            _externalIssueImpactsAppService = externalIssueImpactsAppService;
        }

        public ActionResult Index()
        {
            var model = new ExternalIssueImpactsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ExternalIssueImpacts_Create, AppPermissions.Pages_ExternalIssueImpacts_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetExternalIssueImpactForEditOutput getExternalIssueImpactForEditOutput;

            if (id.HasValue)
            {
                getExternalIssueImpactForEditOutput = await _externalIssueImpactsAppService.GetExternalIssueImpactForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getExternalIssueImpactForEditOutput = new GetExternalIssueImpactForEditOutput
                {
                    ExternalIssueImpact = new CreateOrEditExternalIssueImpactDto()
                };
            }

            var viewModel = new CreateOrEditExternalIssueImpactViewModel()
            {
                ExternalIssueImpact = getExternalIssueImpactForEditOutput.ExternalIssueImpact,
            };

            return View(viewModel);
        }


        public async Task<ActionResult> ViewExternalIssueImpact(int id)
        {
            var getExternalIssueImpactForViewDto = await _externalIssueImpactsAppService.GetExternalIssueImpactForView(id);

            var model = new ExternalIssueImpactViewModel()
            {
                ExternalIssueImpact = getExternalIssueImpactForViewDto.ExternalIssueImpact
            };

            return View(model);
        }


    }
}