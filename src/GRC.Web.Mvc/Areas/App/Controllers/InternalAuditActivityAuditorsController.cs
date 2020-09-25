using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditActivityAuditors;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivityAuditors)]
    public class InternalAuditActivityAuditorsController : GRCControllerBase
    {
        private readonly IInternalAuditActivityAuditorsAppService _internalAuditActivityAuditorsAppService;

        public InternalAuditActivityAuditorsController(IInternalAuditActivityAuditorsAppService internalAuditActivityAuditorsAppService)
        {
            _internalAuditActivityAuditorsAppService = internalAuditActivityAuditorsAppService;
        }

        public ActionResult Index()
        {
            var model = new InternalAuditActivityAuditorsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivityAuditors_Create, AppPermissions.Pages_InternalAuditActivityAuditors_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInternalAuditActivityAuditorForEditOutput getInternalAuditActivityAuditorForEditOutput;

				if (id.HasValue){
					getInternalAuditActivityAuditorForEditOutput = await _internalAuditActivityAuditorsAppService.GetInternalAuditActivityAuditorForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalAuditActivityAuditorForEditOutput = new GetInternalAuditActivityAuditorForEditOutput{
						InternalAuditActivityAuditor = new CreateOrEditInternalAuditActivityAuditorDto()
					};
				}

				var viewModel = new CreateOrEditInternalAuditActivityAuditorViewModel()
				{
					InternalAuditActivityAuditor = getInternalAuditActivityAuditorForEditOutput.InternalAuditActivityAuditor,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInternalAuditActivityAuditor(int id)
        {
			var getInternalAuditActivityAuditorForViewDto = await _internalAuditActivityAuditorsAppService.GetInternalAuditActivityAuditorForView(id);

            var model = new InternalAuditActivityAuditorViewModel()
            {
                InternalAuditActivityAuditor = getInternalAuditActivityAuditorForViewDto.InternalAuditActivityAuditor
            };

            return View(model);
        }


    }
}