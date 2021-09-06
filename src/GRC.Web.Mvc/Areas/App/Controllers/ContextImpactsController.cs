using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ContextImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ContextImpacts)]
    public class ContextImpactsController : GRCControllerBase
    {
        private readonly IContextImpactsAppService _contextImpactsAppService;

        public ContextImpactsController(IContextImpactsAppService contextImpactsAppService)
        {
            _contextImpactsAppService = contextImpactsAppService;
        }

        public ActionResult Index()
        {
            var model = new ContextImpactsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ContextImpacts_Create, AppPermissions.Pages_ContextImpacts_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetContextImpactForEditOutput getContextImpactForEditOutput;

            if (id.HasValue)
            {
                getContextImpactForEditOutput = await _contextImpactsAppService.GetContextImpactForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getContextImpactForEditOutput = new GetContextImpactForEditOutput
                {
                    ContextImpact = new CreateOrEditContextImpactDto()
                };
            }

            var viewModel = new CreateOrEditContextImpactViewModel()
            {
                ContextImpact = getContextImpactForEditOutput.ContextImpact,
            };

            return View(viewModel);
        }


        public async Task<ActionResult> ViewContextImpact(int id)
        {
            var getContextImpactForViewDto = await _contextImpactsAppService.GetContextImpactForView(id);

            var model = new ContextImpactViewModel()
            {
                ContextImpact = getContextImpactForViewDto.ContextImpact
            };

            return View(model);
        }


    }
}