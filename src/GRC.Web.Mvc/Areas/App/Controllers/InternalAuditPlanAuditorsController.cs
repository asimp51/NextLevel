using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditPlanAuditors;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlanAuditors)]
    public class InternalAuditPlanAuditorsController : GRCControllerBase
    {
        private readonly IInternalAuditPlanAuditorsAppService _internalAuditPlanAuditorsAppService;

        public InternalAuditPlanAuditorsController(IInternalAuditPlanAuditorsAppService internalAuditPlanAuditorsAppService)
        {
            _internalAuditPlanAuditorsAppService = internalAuditPlanAuditorsAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalAuditPlanAuditorsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlanAuditors_Create, AppPermissions.Pages_InternalAuditPlanAuditors_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInternalAuditPlanAuditorForEditOutput getInternalAuditPlanAuditorForEditOutput;

				if (id.HasValue){
					getInternalAuditPlanAuditorForEditOutput = await _internalAuditPlanAuditorsAppService.GetInternalAuditPlanAuditorForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalAuditPlanAuditorForEditOutput = new GetInternalAuditPlanAuditorForEditOutput{
						InternalAuditPlanAuditor = new CreateOrEditInternalAuditPlanAuditorDto()
					};
				}

				var viewModel = new CreateOrEditInternalAuditPlanAuditorViewModel()
				{
					InternalAuditPlanAuditor = getInternalAuditPlanAuditorForEditOutput.InternalAuditPlanAuditor,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInternalAuditPlanAuditor(int id)
        {
			var getInternalAuditPlanAuditorForViewDto = await _internalAuditPlanAuditorsAppService.GetInternalAuditPlanAuditorForView(id);

            var model = new InternalAuditPlanAuditorViewModel()
            {
                InternalAuditPlanAuditor = getInternalAuditPlanAuditorForViewDto.InternalAuditPlanAuditor
            };

            return View(model);
        }


    }
}