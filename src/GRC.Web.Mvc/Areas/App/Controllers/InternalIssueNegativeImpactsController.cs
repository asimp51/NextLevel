using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalIssueNegativeImpacts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalIssueNegativeImpacts)]
    public class InternalIssueNegativeImpactsController : GRCControllerBase
    {
        private readonly IInternalIssueNegativeImpactsAppService _internalIssueNegativeImpactsAppService;

        public InternalIssueNegativeImpactsController(IInternalIssueNegativeImpactsAppService internalIssueNegativeImpactsAppService)
        {
            _internalIssueNegativeImpactsAppService = internalIssueNegativeImpactsAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalIssueNegativeImpactsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_InternalIssueNegativeImpacts_Create, AppPermissions.Pages_InternalIssueNegativeImpacts_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetInternalIssueNegativeImpactForEditOutput getInternalIssueNegativeImpactForEditOutput;

				if (id.HasValue){
					getInternalIssueNegativeImpactForEditOutput = await _internalIssueNegativeImpactsAppService.GetInternalIssueNegativeImpactForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalIssueNegativeImpactForEditOutput = new GetInternalIssueNegativeImpactForEditOutput{
						InternalIssueNegativeImpact = new CreateOrEditInternalIssueNegativeImpactDto()
					};
				}

				var viewModel = new CreateOrEditInternalIssueNegativeImpactModalViewModel()
				{
					InternalIssueNegativeImpact = getInternalIssueNegativeImpactForEditOutput.InternalIssueNegativeImpact,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewInternalIssueNegativeImpactModal(int id)
        {
			var getInternalIssueNegativeImpactForViewDto = await _internalIssueNegativeImpactsAppService.GetInternalIssueNegativeImpactForView(id);

            var model = new InternalIssueNegativeImpactViewModel()
            {
                InternalIssueNegativeImpact = getInternalIssueNegativeImpactForViewDto.InternalIssueNegativeImpact
            };

            return PartialView("_ViewInternalIssueNegativeImpactModal", model);
        }


    }
}