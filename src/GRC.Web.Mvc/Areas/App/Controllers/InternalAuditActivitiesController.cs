using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditActivities;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivities)]
    public class InternalAuditActivitiesController : GRCControllerBase
    {
        private readonly IInternalAuditActivitiesAppService _internalAuditActivitiesAppService;

        public InternalAuditActivitiesController(IInternalAuditActivitiesAppService internalAuditActivitiesAppService)
        {
            _internalAuditActivitiesAppService = internalAuditActivitiesAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalAuditActivitiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivities_Create, AppPermissions.Pages_InternalAuditActivities_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInternalAuditActivityForEditOutput getInternalAuditActivityForEditOutput;

				if (id.HasValue){
					getInternalAuditActivityForEditOutput = await _internalAuditActivitiesAppService.GetInternalAuditActivityForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalAuditActivityForEditOutput = new GetInternalAuditActivityForEditOutput{
						InternalAuditActivity = new CreateOrEditInternalAuditActivityDto()
					};
				getInternalAuditActivityForEditOutput.InternalAuditActivity.StartTime = DateTime.Now;
				getInternalAuditActivityForEditOutput.InternalAuditActivity.EndTime = DateTime.Now;
				}

				var viewModel = new CreateOrEditInternalAuditActivityViewModel()
				{
					InternalAuditActivity = getInternalAuditActivityForEditOutput.InternalAuditActivity,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInternalAuditActivity(int id)
        {
			var getInternalAuditActivityForViewDto = await _internalAuditActivitiesAppService.GetInternalAuditActivityForView(id);

            var model = new InternalAuditActivityViewModel()
            {
                InternalAuditActivity = getInternalAuditActivityForViewDto.InternalAuditActivity
            };

            return View(model);
        }


    }
}