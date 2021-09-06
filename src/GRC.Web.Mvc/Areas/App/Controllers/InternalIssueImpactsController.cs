using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalIssueImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalIssueImpacts)]
    public class InternalIssueImpactsController : GRCControllerBase
    {
        private readonly IInternalIssueImpactsAppService _internalIssueImpactsAppService;

        public InternalIssueImpactsController(IInternalIssueImpactsAppService internalIssueImpactsAppService)
        {
            _internalIssueImpactsAppService = internalIssueImpactsAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalIssueImpactsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }


        [AbpMvcAuthorize(AppPermissions.Pages_InternalIssueImpacts_Create, AppPermissions.Pages_InternalIssueImpacts_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetInternalIssueImpactForEditOutput getInternalIssueImpactForEditOutput;

            if (id.HasValue)
            {
                getInternalIssueImpactForEditOutput = await _internalIssueImpactsAppService.GetInternalIssueImpactForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getInternalIssueImpactForEditOutput = new GetInternalIssueImpactForEditOutput
                {
                    InternalIssueImpact = new CreateOrEditInternalIssueImpactDto()
                };
            }

            var viewModel = new CreateOrEditInternalIssueImpactModalViewModel()
            {
                InternalIssueImpact = getInternalIssueImpactForEditOutput.InternalIssueImpact,
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }


        public async Task<PartialViewResult> ViewInternalIssueImpactModal(int id)
        {
            var getInternalIssueImpactForViewDto = await _internalIssueImpactsAppService.GetInternalIssueImpactForView(id);

            var model = new InternalIssueImpactViewModel()
            {
                InternalIssueImpact = getInternalIssueImpactForViewDto.InternalIssueImpact
            };

            return PartialView("_ViewInternalIssueImpactModal", model);
        }


    }
}