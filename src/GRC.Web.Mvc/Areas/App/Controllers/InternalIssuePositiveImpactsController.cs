using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalIssuePositiveImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalIssuePositiveImpacts)]
    public class InternalIssuePositiveImpactsController : GRCControllerBase
    {
        private readonly IInternalIssuePositiveImpactsAppService _internalIssuePositiveImpactsAppService;

        public InternalIssuePositiveImpactsController(IInternalIssuePositiveImpactsAppService internalIssuePositiveImpactsAppService)
        {
            _internalIssuePositiveImpactsAppService = internalIssuePositiveImpactsAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalIssuePositiveImpactsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_InternalIssuePositiveImpacts_Create, AppPermissions.Pages_InternalIssuePositiveImpacts_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetInternalIssuePositiveImpactForEditOutput getInternalIssuePositiveImpactForEditOutput;

				if (id.HasValue){
					getInternalIssuePositiveImpactForEditOutput = await _internalIssuePositiveImpactsAppService.GetInternalIssuePositiveImpactForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalIssuePositiveImpactForEditOutput = new GetInternalIssuePositiveImpactForEditOutput{
						InternalIssuePositiveImpact = new CreateOrEditInternalIssuePositiveImpactDto()
					};
				}

				var viewModel = new CreateOrEditInternalIssuePositiveImpactModalViewModel()
				{
					InternalIssuePositiveImpact = getInternalIssuePositiveImpactForEditOutput.InternalIssuePositiveImpact,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewInternalIssuePositiveImpactModal(int id)
        {
			var getInternalIssuePositiveImpactForViewDto = await _internalIssuePositiveImpactsAppService.GetInternalIssuePositiveImpactForView(id);

            var model = new InternalIssuePositiveImpactViewModel()
            {
                InternalIssuePositiveImpact = getInternalIssuePositiveImpactForViewDto.InternalIssuePositiveImpact
            };

            return PartialView("_ViewInternalIssuePositiveImpactModal", model);
        }


    }
}